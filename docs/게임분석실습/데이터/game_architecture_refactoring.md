# 게임 시스템 확장 아키텍처 설계서 (객체지향 및 데이터 주도형)

본 문서는 기존의 절차적/정적 데이터 기반 게임 로직을 유지보수성과 확장성이 뛰어난 **객체지향(OOP) 및 데이터 주도형(Data-Driven) 아키텍처**로 리팩토링하기 위한 클래스 구조 및 핵심 메커니즘을 정의합니다.

---

## 1. 몬스터 다양화: Enemy 클래스 상속 및 팩토리 패턴

기존의 스테이지별 단일 스탯(`enemyHp`, `enemySpeed`) 구조에서 벗어나, 행동 패턴(AI)과 외형이 다른 몬스터 타입을 데이터로 분리하고 팩토리 패턴으로 인스턴스화합니다.

### 1.1 데이터 구조 확장 (`GAME_DATA.enemyTypes`)
* 몬스터 프리셋(`rusher`, `tank`, `shooter`, `splitter` 등)의 기본 스탯과 외형 속성을 데이터로 정의합니다.
* 각 스테이지 데이터에는 등장 몬스터 풀과 가중치(`spawnPool`)를 지정하여 확률 기반 스폰을 처리합니다.

```javascript
const GAME_DATA = {
  enemyTypes: {
    rusher: { hp: 50, speed: 180, radius: 14, color: "#ff4d4d", aiType: "melee" },
    tank: { hp: 250, speed: 70, radius: 24, color: "#8c8c8c", aiType: "melee" },
    shooter: { hp: 80, speed: 100, radius: 16, color: "#4da6ff", aiType: "ranged", attackRange: 300 },
    splitter: { hp: 120, speed: 110, radius: 20, color: "#b366ff", aiType: "splitter", spawnCount: 2 }
  },
  stages: [
    {
      stage: 1,
      spawnPool: [
        { type: "rusher", weight: 70 },
        { type: "shooter", weight: 30 }
      ]
    }
  ]
};
```

### 1.2 클래스 계층 구조
* **`BaseEnemy` (추상 기반 클래스)**: 위치, 체력, 이동 속도, 공통 이동 처리, SAT 물리 충돌 및 피격 데미지 처리를 담당합니다.
* **`MeleeEnemy` (근접 추적형)**: 플레이어를 최단 경로로 추적하며 접촉 시 근접 공격을 수행하도록 `updateAI()`를 구현합니다.
* **`RangedEnemy` (원거리 사격형)**: 플레이어와 일정 사거리를 유지하면서 주기적으로 적 탄환(`Projectile`)을 발사하도록 `updateAI()`를 재정의합니다.
* **`SplitterEnemy` (분열형)**: 사망 이벤트(`onDeath()`) 발생 시 지정된 수(예: 소형 몬스터 2마리)의 하위 몬스터를 현재 위치 주변에 소환합니다.
* **`EnemyFactory`**: `spawnPool`의 가중치를 계산하여 타입을 결정하고, 알맞은 파생 클래스 인스턴스를 생성하여 반환합니다.

---

## 2. 파괴 가능한 환경 오브젝트 & 연쇄 폭발: Obstacle 클래스화

기존의 단순 좌표 배열(`Array<{x, y}>`) 형태의 장애물을 상태와 체력을 가질 수 있는 객체 인스턴스로 승격시킵니다.

### 2.1 클래스 구조
* **`PolygonObstacle` (기본 벽/지형)**: 정점(`vertices`) 데이터를 기반으로 기존과 동일하게 SAT 충돌 판정 및 객체 밀어내기(Push-out) 물리 연산만 수행합니다.
* **`DestructibleObstacle` (상자, 폭탄통 등)**: `PolygonObstacle`을 상속받으며, 다음 속성과 메서드를 추가로 가집니다.
  * `hp`: 오브젝트 내구도
  * `isDestructible`: 파괴 가능 여부 플래그 (`true`)
  * `takeDamage(amount)`: 피격 시 체력을 감소시키고 `hp <= 0`일 때 `onDestroyEffect()`를 실행합니다.
  * `onDestroyEffect()`: 파괴 시 아이템 드롭, 파편 생성 또는 폭발 트리거를 발동합니다.

### 2.2 연쇄 폭발(Chain Reaction) 메커니즘
1. 폭탄통(`ExplosiveBarrel`)의 `hp <= 0`이 되면 `onDestroyEffect()` 내부에서 `ExplosionManager.trigger(x, y, radius, damage)`를 호출합니다.
2. `ExplosionManager`는 `SAT.circleVsCircle` 충돌 검사를 활용해 폭발 반경(`radius`) 내에 있는 모든 엔티티(적, 플레이어, 다른 `DestructibleObstacle`)를 탐색합니다.
3. 탐지된 대상들에게 광역 데미지(`damage`)를 일괄 적용합니다.
4. 반경 내의 또 다른 폭탄통이 광역 데미지를 입어 `hp <= 0`이 되면 동일한 로직이 재귀적으로 발동하여 자연스러운 **연쇄 폭발**을 일으킵니다.

---

## 3. 무기 시스템 확장: Weapon 클래스 및 투사체 전략 분리

무기 종류가 다양해짐에 따라 발사 메커니즘과 탄환의 특수 효과를 독립된 객체로 분리하여 확장성을 확보합니다.

### 3.1 클래스 구조
* **`Weapon` (무기 캡슐화)**:
  * 발사 쿨타임(`fireRate`), 반동(`recoil`), 현재 탄약 및 최대 탄창(`ammo`, `maxAmmo`), 재장전 시간(`reloadTime`) 상태를 자체 관리합니다.
  * `fire(origin, angle)` 메서드를 통해 단발, 산탄(Shotgun), 점사, 연사 예열 등 무기별 고유 발사 패턴을 캡슐화하여 `Projectile` 인스턴스를 생성합니다.
* **`Projectile` (투사체 전략 확장)**:
  * 단순 직진 이동 및 1회 충돌 소멸 로직에서 벗어나, 속성 조합만으로 다양한 탄환을 표현할 수 있도록 충돌 로직을 단일화합니다.
  * `pierceCount`: 관통 가능 횟수 (0보다 크면 적중 시 소멸하지 않고 카운트 차감)
  * `aoeRadius`: 착탄 또는 소멸 시 `ExplosionManager`를 호출하여 광역 폭발 피해를 입히는 반경
  * `homing`: 타겟을 향해 진행 방향을 보정하는 유도 성능 계수

---

## 4. 스테이지 연동형 상점: ShopSystem & 해금 조건

고정된 아이템 목록을 렌더링하는 방식에서 벗어나, 플레이어의 진행도와 구매 이력에 따라 동적으로 상점 목록을 구성합니다.

### 4.1 데이터 구조 예시
```javascript
const SHOP_ITEMS = [
  { id: "plasma_rifle", name: "PLASMA RIFLE", cost: 250, unlockStage: 2, maxPurchases: 1, type: "weapon" },
  { id: "max_hp_up", name: "MAX HP +20", cost: 100, unlockStage: 1, maxPurchases: 5, type: "upgrade" }
];
```

### 4.2 동작 방식 (`ShopSystem`)
* **`getAvailableItems(currentStage, playerState)`**:
  * **스테이지 필터링**: 아이템의 `unlockStage <= currentStage` 조건을 만족하는 상품만 필터링하여 반환합니다.
  * **구매 제한 처리**: `playerState`의 구매 기록을 조회하여 `purchaseCount >= maxPurchases`인 단발성 무기나 최대 강화 완료 업그레이드는 목록에서 제외하거나 `'SOLD OUT'` 상태로 UI에 렌더링합니다.

---

## 5. 전체 구조 요약 비교

| 영역 | 기존 구조 (절차적 / 정적 데이터) | 확장 구조 (객체지향 / 데이터 주도형) |
| :--- | :--- | :--- |
| **몬스터** | 스테이지별 단일 스탯 객체 (`enemyHp`, `enemySpeed`) | `EnemyFactory` + `BaseEnemy` 파생 클래스 (`Melee`, `Ranged`, `Splitter`) |
| **장애물** | 단순 정점 배열 `Array<{x, y}>` | `PolygonObstacle` 및 `DestructibleObstacle` 상속 (연쇄 폭발 연동) |
| **무기** | `shootWeapon()` 함수 내 조건문 하드코딩 | `Weapon` 인스턴스 (발사/재장전 캡슐화) + `Projectile` 속성 확장 |
| **상점** | 고정된 5개 배열 순회 렌더링 | `ShopSystem` (스테이지 진행도 및 최대 구매 횟수 기반 동적 필터링) |
