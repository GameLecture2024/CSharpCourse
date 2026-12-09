# SAT 기하학 도형 보스 전투 및 패턴 스케줄링 설계서

## 1. 시스템 개요
본 문서는 **분리축 이론(Separating Axis Theorem, SAT)** 기반의 3D 충돌 판정을 사용하는 기하학 도형 보스의 AI 상태 머신, 하이브리드 패턴 스케줄러(`PatternScheduler`), 그리고 5가지 핵심 패턴의 실행 로직을 정의합니다.

---

## 2. SAT 물리 및 충돌 파이프라인 (`SATCollider`)

### 2.1. 월드 축 및 정점 갱신 (`UpdateTransform`)
보스 및 파생 개체(투사체, 분신, 낙하 블록)의 위치($P$), 회전($R$), 스케일($S$)이 변경될 때마다 월드 공간 기준 SAT 연산 데이터를 갱신합니다.
* **월드 정점 변환:** $V_{world} = R \cdot (S \odot V_{local}) + P$
* **분리축 후보군 (`worldAxes`) 구성 (3D 다면체 기준):**
  1. 개체 A의 모든 면 법선 벡터 ($ec{n}_{A,i}$)
  2. 개체 B의 모든 면 법선 벡터 ($ec{n}_{B,j}$)
  3. 두 개체의 모든 모서리(Edge) 방향 벡터 간 외적 ($ec{e}_{A,i} 	imes ec{e}_{B,j}$, 영벡터 제외 후 정규화)

### 2.2. 충돌 및 최소 이동 벡터(MTV) 산출 (`CheckCollision`)
* 모든 분리축 후보에 대해 두 다면체의 월드 정점을 투영($p = V_{world} \cdot ec{axis}$)하여 `[min, max]` 구간을 계산합니다.
* 단 하나의 축이라도 구간이 겹치지 않으면 `isIntersecting = false`를 즉시 반환합니다(Early Exit).
* 모든 축에서 겹침이 발생하면 겹침 폭(`overlap`)이 가장 작은 축을 선택해 **최소 침투 깊이(`penetrationDepth`)**와 **충돌 법선(`collisionNormal`)**을 반환합니다.

---

## 3. 보스 핵심 상태 머신 (`GeometricBossController`)

보스는 매 물리 프레임(`FixedUpdate`)마다 현재 상태에 따라 로직을 분기합니다.

```text
[Idle] ──(스케줄러 패턴 선택)──▶ [Telegraph (전조)]
  ▲                                      │
  │                                (전조 시간 만료)
  │                                      ▼
[Recovery (후딜레이)] ◀──(종료 조건)── [Executing (패턴 실행)]
  │
  └──(특수 기믹 파훼 시)──▶ [Groggy (그로기)] ──▶ [Idle]
```

* **페이즈 구분 (`currentPhase`):**
  * **Phase 1:** HP `100% ~ 61%` (기본 패턴 위주 운용)
  * **Phase 2:** HP `60% ~ 31%` (특수 패턴 해금 및 콤보 연계 활성화)
  * **Phase 3:** HP `30% ~ 0%` (후딜레이 단축 및 광폭화 가중치 적용)

---

## 4. 하이브리드 패턴 스케줄링 로직 (`PatternScheduler`)

스케줄러는 매 프레임 전투 상황 데이터(`BattleContext`)를 수집하여 다음 실행할 패턴을 결정합니다.

### 4.1. 패턴 선택 우선순위 알고리즘 (`SelectNextPattern`)
1. **1순위: 강제 실행 큐 (`forcedNextQueue`) 확인**
   * 큐에 예약된 패턴 ID가 존재하면 거리/쿨타임 조건을 무시하고 최우선으로 꺼내 실행합니다.
   * **페이즈 트리거:** HP가 `60%` 이하로 떨어지는 순간 `Pattern_TessellationDrop(낙하)`을, `30%` 이하로 떨어지는 순간 `Pattern_MitosisSurround(분열)`을 큐에 1회 강제 삽입합니다.
   * **콤보 연계:** 특정 패턴 종료 시 `EnqueueComboChain()`을 통해 후속 연계 패턴을 예약합니다.
2. **2순위: 후보군 필터링 (Filtering)**
   * 직전에 실행한 패턴(`lastExecutedID`) 제외 (연속 중복 방지)
   * 개별 쿨타임(`cooldownTimers[id] > 0`)이 남은 패턴 제외
   * 현재 플레이어와의 거리(`distanceToPlayer`)가 패턴의 유효 교전 거리(`validRange`) 밖인 패턴 제외
3. **3순위: 유틸리티 가중치 룰렛 (`EvaluateUtilityWeight`)**
   * 필터링을 통과한 후보 패턴들의 동적 가중치($W_{final}$)를 계산한 뒤 가중치 기반 랜덤(Roulette Wheel Selection)으로 최종 선택합니다.

$$W_{final} = W_{base} 	imes M_{distance} 	imes M_{phase} 	imes M_{context}$$

| 패턴 ID | 기본 가중치 ($W_{base}$) | 유효 거리 (`validRange`) | 동적 가중치 보정 규칙 ($M_{context}$) |
| :--- | :---: | :---: | :--- |
| **Pattern 1: 회전 돌진** | `30` | `5m ~ 35m` | 플레이어와 거리가 `10m` 이하일 때 가중치 `1.5배` |
| **Pattern 2: 파편 사출** | `35` | `10m ~ 50m` | 플레이어와 거리가 `20m` 이상일 때 가중치 `1.6배` |
| **Pattern 3: 레이저 스윕** | `25` | `0m ~ 25m` | 플레이어가 지면에 체공(`!isPlayerAirborne`) 중일 때 `1.4배` |
| **Pattern 4: 분열 포위** | `15` | `0m ~ 50m` | Phase 2 이상부터 해금, 쿨타임 `25초` |
| **Pattern 5: 도형 낙하** | `20` | `8m ~ 45m` | 필드 내 낙하 블록(`activeBlockCount`)이 `0개`일 때 `1.8배` |

### 4.2. 가변 후딜레이 연산 (`CalculateRecoveryDuration`)
패턴이 종료(`Completed`)되면 보스는 `Recovery` 상태로 진입하며, 체력이 낮아질수록 공격 템포가 빨라집니다.

$$T_{recovery} = T_{base\_recovery} 	imes \max(0.5,\ 0.5 + 0.5 	imes 	ext{bossHPRatio})$$

---

## 5. 5대 패턴 상세 실행 로직

### 패턴 1: 회전 및 축 변형 돌진 (`Pattern_RotationCharge`)
* **Enter (전조 및 타겟팅):**
  * 시전 직전 플레이어의 현재 월드 좌표를 스냅샷으로 저장하고 수평 방향 벡터($ec{D}_{charge}$)를 고정합니다.
* **Execute (실행):**
  * $ec{D}_{charge}$ 방향으로 등가속도 이동을 수행합니다.
  * 동시에 보스의 로컬 X/Y축 각속도(`spinAngularVel`)를 적용해 고속 회전시키며 **매 프레임 `SATCollider.UpdateTransform()`을 호출**해 투영 히트박스를 실시간으로 변화시킵니다.
* **종료 조건 (`Exit`):**
  * 맵 외곽 경계(Wall), 플레이어, 또는 필드에 생성된 `TerrainSATBlock`과 SAT 충돌(`isIntersecting == true`) 발생 시 즉시 정지합니다.
  * 최대 돌진 거리(`maxChargeDist`) 도달 시 종료합니다.

### 패턴 2: 기하학 파편 사출 (`Pattern_VertexBarrage`)
* **Enter:**
  * 보스 본체의 현재 `worldVertices` 배열에서 플레이어를 향하는 전방 반구(Hemisphere)에 위치한 꼭짓점 인덱스를 추출합니다.
* **Execute:**
  * `fireInterval` 간격으로 추출된 꼭짓점 월드 좌표에서 소형 정사면체 투사체(`SATProjectile`)를 스폰하여 플레이어 방향으로 발사합니다.
  * 투사체가 벽면 또는 `TerrainSATBlock`과 SAT 충돌하면 충돌 법선($ec{N}$)을 이용해 반사 벡터를 계산하고 바운스 횟수(`remainingBounces`)를 차감합니다.
  * $$ec{V}_{reflect} = ec{V}_{in} - 2(ec{V}_{in} \cdot ec{N})ec{N}$$
* **종료 조건 (`Exit`):**
  * 지정된 사출 횟수(`burstCount`)를 모두 발사하면 패턴을 종료합니다. (스폰된 투사체는 독립 생명주기로 동작)

### 패턴 3: 공간 분할 레이저 스윕 (`Pattern_LaserGridSweep`)
* **Enter:**
  * 보스가 지정된 고도(`hoverHeight`)로 수직 부양하고, 보스 중심을 기준으로 십자(+) 형태를 이루는 얇고 긴 직육면체 OBB(`SATCollider[]`) 2개를 생성합니다.
* **Execute:**
  * 전조 시간 후 레이저 판정을 활성화(`isBeamActive = true`)하고, 일정 각속도(`sweepAngularSpeed`)로 월드 Y축 기준 회전 스윕을 수행합니다.
  * 매 프레임 회전된 레이저 OBB의 분리축을 갱신하여 플레이어 `SATCollider`와의 겹침 여부를 검사합니다. (플레이어는 점프, 슬라이딩, 또는 빔 사이의 사각지대로 이동하여 회피)
* **종료 조건 (`Exit`):**
  * 스윕 지속 시간(`sweepDuration`) 만료 시 레이저 OBB를 제거하고 지면 고도로 복귀합니다.

### 패턴 4: 도형 분열 및 포위 (`Pattern_MitosisSurround`) — *특수 패턴*
* **Enter:**
  * 보스 본체의 렌더링과 `mainCollider`를 비활성화(`SetBodyVisibilityAndCollision(false)`)합니다.
  * 플레이어 위치를 중심으로 반지름 $R$인 원형 궤도상에 `3~4개`의 분신 개체(`SubPolyhedronEntity`)를 균등 각도로 스폰하며, 이 중 무작위 1개에 본체 코어 플래그(`isRealCore = true`)를 부여합니다.
* **Execute:**
  * **1단계 (Orbit):** 분신들이 플레이어 주위를 공전하며 조준선을 표시합니다.
  * **2단계 (Dash):** 분신들이 순차적으로 플레이어 위치를 향해 직선 돌진합니다.
  * **파훼 기믹 (`OnCoreCloneDestroyed`):** 플레이어가 코어 분신(`isRealCore == true`)에 일정 피해를 입혀 파괴하면, 나머지 분신을 즉시 소멸시키고 본체를 해당 위치에 강제 재소환하며 **그로기(`TriggerGroggy`)** 상태로 전이합니다.
* **종료 조건 (`Exit`):**
  * 모든 분신이 돌진을 마치고 중앙으로 재합체(`Recombine`)하거나, 코어 분신이 파괴되면 종료합니다.

### 패턴 5: 중력 역전 및 도형 낙하 (`Pattern_TessellationDrop`) — *특수 패턴*
* **Enter:**
  * 보스가 수직으로 길게 변형(Scale Y 증가)하며 공중으로 도약합니다.
* **Execute:**
  * `dropWaveCount` 횟수만큼 플레이어의 현재 위치(및 이동 예측 지점) 상공 `spawnHeight` 높이에 거대 다면체 블록(`TerrainSATBlock`)을 순차 스폰합니다.
  * 스폰된 블록은 중력 가속도(`gravityAccel`)로 낙하하며, 낙하 중(`!isGrounded`) 플레이어와 SAT 충돌 시 큰 피해를 입힙니다.
  * 지면과 SAT 충돌하면 `isGrounded = true`로 전환되어 일정 시간(`blockLifeTime`) 동안 필드의 **동적 엄폐물(Static Collider)** 역할을 수행합니다.
* **종료 조건 (`Exit`):**
  * 모든 블록이 투하되면 보스가 착지하며 패턴을 종료합니다.
  * 종료 시 `40%` 확률로 `scheduler.EnqueueComboChain(PatternID.RotationCharge)`를 호출하여, 방금 생성된 블록 지형을 보스가 돌진으로 파괴하는 후속 콤보를 예약합니다.
