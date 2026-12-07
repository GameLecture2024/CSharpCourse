<!--
  게임 분석 템플릿
  - ( ) 안의 안내 문장과 빈칸을 채우고, 다 쓰면 안내 문장은 지웁니다.
  - 그림은 images 폴더의 같은 이름 PNG를 바꿔 넣으면 그대로 보입니다.
  - 이런 주석은 미리보기에 보이지 않습니다. 다 쓴 뒤 지워도 됩니다.
  - 채운 예시: ../example-tetris/tetris-analysis.md
-->

# 게임 : ConsoleAction

| 항목 | 내용 |
| --- | --- |
| 게임 제목 | ConsoleAction  |
| 출시 연도 · 개발 | 2026|
| 장르 | 2D Action |
| 분석한 사람 | 김동훈 |
| 분석 날짜 | 2026-12-07 |

> **한 줄 요약:** 콘솔 엔진에 애니메이션 구현 - Sprite 애니메이션

---

## 1. 실제 게임 분석

### 1-1. 게임 화면

![게임 화면](images/game-screen.png)

*그림 1. (어떤 장면인지 한 줄 설명) · 출처: (직접 캡처 / 가져온 곳)*

<!-- 분석할 요소가 한 화면에 다 보이는 장면을 고릅니다. 장면이 더 필요하면 game-screen-2.png처럼 파일을 추가하고 위 줄을 복사합니다. -->

## 2. 클래스 설계

### 2-1. 클래스 다이어그램

![클래스 다이어그램](images/class_diagram.svg)

*그림 2. (게임 제목) 클래스 다이어그램 · 그린 도구: (draw.io / PowerPoint / 손그림 사진 등)*

<!--
  UML 표기법
  - 상자: 위 칸 = 클래스 이름, 가운데 칸 = 필드, 아래 칸 = 메서드
  - + public, - private, # protected
  - 추상 클래스: 이름을 기울여 쓰거나 «abstract», 인터페이스: «interface»
  - 실선 + 빈 삼각형 = 상속, 점선 + 빈 삼각형 = 인터페이스 구현
  - 검은 마름모 = 포함 (전체가 부분을 만들고 가진다)
  - 실선 화살표 = 연관 (필드로 가리킨다), 점선 화살표 = 사용 · 생성
-->

![애니메이션 상태 다이어그램](images/animation_state_diagram.svg)

### 2-2. 클래스 설명

<!-- 종류: 클래스 / 추상 클래스 / 인터페이스 / 열거형. 상속·구현하면 "(부모 상속)"처럼 함께 씁니다. -->

| 클래스 | 종류 | 가진 것 (필드) | 하는 것 (메서드) | 이렇게 나눈 이유 |
| --- | --- | --- | --- | --- |
| `Program` | 클래스 | `ScreenWidth`, `ScreenHeight` | `Main` | 게임 초기화와 `deltaTime` 계산, 메인 루프 실행만 전담하는 진입점 역할을 분리하기 위함 |
| `ConsoleRenderer` | 클래스 | `Width`, `Height`, `_hConsole`, `_buffer`, `_rect` | `Clear`, `DrawText`, `DrawSprite`, `Render`, `GetVisualWidth`, `IsWideChar` | Win32 API 더블 버퍼링과 한글 2칸 비율 보정 로직을 캡슐화하여 플리커링을 방지하기 위함 |
| `Input` | 정적 클래스 | `_prev`, `_curr` | `Update`, `GetKeyDown`, `GetKey`, `GetKeyUp` | 키 입력의 이전/현재 프레임 상태를 추적해 눌렀을 때·누르고 있을 때·뗐을 때를 구분하기 위함 |
| `KeyCode` | 열거형 | `Left`, `Up`, `Right`, `Down`, `Enter`, `Space`, `Z`, `X`, `D1`, `D2`, `Escape` | - | 가상 키 코드(Virtual-Key) 숫자를 직관적인 이름으로 매핑해 가독성을 높이기 위함 |
| `GameObject` | 클래스 | `Name`, `Tag`, `X`, `Y`, `IsActive`, `_components` | `AddComponent`, `GetComponent`, `Update`, `Render` | 위치와 식별자만 가진 빈 컨테이너로서 필요한 컴포넌트를 조립해 엔티티를 구성하기 위함 |
| `Component` | 추상 클래스 | `Owner` | `Update`, `Render` | 모든 컴포넌트가 `GameObject`에 부착되어 동일한 생명주기(`Update`, `Render`)로 동작하게 하기 위함 |
| `SpriteAnimator` | 클래스 (`Component` 상속) | `Color`, `_clips`, `CurrentState`, `_frameIndex`, `_timer` | `AddClip`, `Play`, `GetCurrentFrame`, `SyncColliderSize`, `Update`, `Render` | 프레임 기반 애니메이션 재생과 스프라이트 크기에 맞춘 충돌체 크기 자동 동기화를 처리하기 위함 |
| `BoxCollider` | 클래스 (`Component` 상속) | `Width`, `Height`, `OffsetX`, `OffsetY`, `IsTrigger`, `Left`, `Right`, `Top`, `Bottom` | `Intersects` | 스프라이트 크기를 기반으로 AABB 사각형 충돌 영역 계산 및 겹침 판정을 전담하기 위함 |
| `PlayerController` | 클래스 (`Component` 상속) | `State`, `Hp`, `MaxHp`, `AttackPower`, `MoveSpeed`, `Facing`, `_stateTimer`, `_groundY`, `_worldObjects`, `_hasDealtDamageThisSwing` | `Update`, `ChangeState`, `AlignToGround`, `MoveHorizontal`, `CheckMeleeHit` | 플레이어 입력 처리, 자세 전환(서기/앉기/엎드리기), 공격 판정 등 플레이어 전용 제어 로직을 분리하기 위함 |
| `PlayerActionState` | 열거형 | `Idle`, `Walk`, `Attack`, `CombatStance`, `Crouch_Idle`, `Crouch_Walk`, `Crawl_Idle`, `Crawl_Move` | - | 플레이어의 행동 및 자세 상태를 명확히 정의해 상태 머신 전이 오류를 방지하기 위함 |
| `EnemyAI` | 클래스 (`Component` 상속) | `Hp`, `MaxHp`, `RewardGold`, `_player`, `_groundY`, `_attackCooldown`, `_hitFlashTimer` | `TakeDamage`, `Update` | 플레이어 추적, 거리별 공격, 피격 점멸 및 엎드리기 회피 판정 등 적 AI 로직을 분리하기 위함 |
| `IScene` | 인터페이스 | - | `Enter`, `Update`, `Render` | 타이틀·게임·결과·상점 화면 전환 루프를 일관된 규격으로 교체 실행하기 위함 |
| `TitleScene` | 클래스 (`IScene` 구현) | `_progress`, `_blinkTimer` | `Enter`, `Update`, `Render` | 게임 시작 안내 및 조작법 출력, 인게임 진입 처리를 담당하기 위함 |
| `GameScene` | 클래스 (`IScene` 구현) | `_progress`, `_objects`, `_player`, `GroundY` | `Enter`, `CreatePlayer`, `CreateEnemy`, `Update`, `Render` | 스테이지별 엔티티 생성, 전투 진행, 승패 판정 및 결과 씬 전환을 총괄하기 위함 |
| `ResultScene` | 클래스 (`IScene` 구현) | `_progress` | `Enter`, `Update`, `Render` | 스테이지 클리어 여부와 획득 골드를 정산하고 상점 씬으로 연결하기 위함 |
| `ShopScene` | 클래스 (`IScene` 구현) | `_progress`, `_message` | `Enter`, `Update`, `Render` | 획득한 골드로 공격력·체력을 강화하고 다음 전투(`GameScene`)로 루프시키기 위함 |
| `PlayerProgress` | 클래스 | `Stage`, `Gold`, `BonusHp`, `BonusAtk`, `LastStageCleared`, `LastEarnedGold` | - | 씬이 전환되어도 유지되어야 하는 스테이지 진행도와 재화, 영구 강화 수치를 보관하기 위함 |

### 2-3. 관계 설명

| 관계 | 종류 | 설명 |
| --- | --- | --- |
| `SpriteAnimator` → `Component` | 상속 | `Component`를 상속받아 `GameObject`에 부착되며 애니메이션 갱신 및 렌더링을 수행한다. |
| `BoxCollider` → `Component` | 상속 | `Component`를 상속받아 엔티티의 충돌 영역 데이터를 유지한다. |
| `PlayerController` → `Component` | 상속 | `Component`를 상속받아 매 프레임 플레이어의 입력과 상태 머신을 갱신한다. |
| `EnemyAI` → `Component` | 상속 | `Component`를 상속받아 매 프레임 적의 이동 및 공격 AI를 갱신한다. |
| `TitleScene` / `GameScene` / `ResultScene` / `ShopScene` → `IScene` | 구현 | `IScene` 인터페이스를 구현하여 메인 루프가 현재 씬의 종류를 몰라도 동일하게 실행할 수 있게 한다. |
| `GameObject` → `Component` | 포함 | `GameObject`가 내부 리스트(`_components`)로 여러 컴포넌트를 소유하며 생명주기를 함께 관리한다. |
| `GameScene` → `GameObject` | 포함 | `GameScene`이 플레이어와 적 `GameObject` 목록(`_objects`)을 생성하고 관리한다. |
| `TitleScene` → `GameScene` → `ResultScene` → `ShopScene` → `GameScene` | 연관 | 각 씬의 `Update` 반환값을 통해 다음 씬 인스턴스를 생성하여 게임 전체 순환 루프를 형성한다. |
| `SpriteAnimator` → `BoxCollider` | 연관 | 애니메이션 상태나 프레임이 바뀔 때 `SyncColliderSize`를 통해 `BoxCollider`의 가로·세로 크기를 갱신한다. |
| `PlayerController` / `EnemyAI` → `Input` / `ConsoleRenderer` | 사용 | 입력 조회(`Input.GetKey*`) 및 화면 출력(`ConsoleRenderer.Draw*`)을 위해 유틸리티 기능을 호출한다. |

### 2-4. 설계 판단

- **추상 클래스로 만든 것과 이유:** `Component`를 추상 클래스로 설계했습니다. 모든 컴포넌트는 자신을 소유한 `GameObject Owner` 필드를 공통으로 가져야 하며, 렌더링이 필요 없는 컴포넌트(`BoxCollider`, `PlayerController`, `EnemyAI`)도 존재하므로 `Update`와 `Render`에 빈 기본 구현(`virtual`)을 제공해 필요한 메서드만 선택적으로 오버라이드할 수 있게 했습니다.
- **인터페이스로 만든 것과 이유:** `IScene`을 인터페이스로 설계했습니다. 타이틀 화면, 인게임 전투 화면, 결과 화면, 상점 화면은 내부 데이터와 동작 방식이 완전히 다르며 공유할 공통 필드나 기본 구현이 없기 때문에, 오직 `Enter()`, `Update()`, `Render()`라는 실행 규약(약속)만 강제하기 위해 인터페이스를 선택했습니다.
- **고민했지만 따로 만들지 않은 클래스와 이유:**
  - **물리/충돌 매니저(`CollisionManager`)**: 다수의 투사체나 복잡한 지형 충돌이 발생한다면 별도의 충돌 매니저 클래스로 분리하는 것이 유리하지만, 현재 게임은 1차원 횡스크롤 지면 위에서 소수의 개체 간 근접 판정만 수행하므로 `BoxCollider.Intersects()` 메서드와 `PlayerController` 내부 검증만으로 충분해 불필요한 클래스 증가를 줄였습니다.
  - **무기/공격 히트박스 별도 엔티티(`AttackHitbox`)**: 공격 판정을 독립된 `GameObject`로 생성할지 고민했으나, 근접 공격 지속 시간이 짧고 플레이어 전방에 고정되므로 `PlayerController.CheckMeleeHit()`에서 플레이어 `BoxCollider` 좌표를 기준으로 즉시 판정하는 구조가 관리 복잡도를 낮추는 데 더 적합하다고 판단했습니다.


## 3. 자료구조와 알고리즘

### 3-1. 알고리즘

#### ① (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 1](images/algo-1.svg)

*그림 5. (그림 설명)*

### 그림 5. 플레이어 상태 전이(FSM) 및 스프라이트·히트박스 타이밍 동기화 알고리즘

* **문제:** 매 프레임 변화하는 키 입력(`Down`/`Hold`/`Up`)과 경과 시간(`deltaTime`)에 따라 플레이어의 자세(`Stand` · `Crouch` · `Crawl`) 및 공격(`Attack` → `CombatStance`) 상태를 오차 없이 전이시키고, 자세 변화로 달라지는 스프라이트 높이와 공격 판정 타이밍을 실시간으로 일치시켜야 한다.
* **단계:**
  1. **타이머 상태 우선 처리 (공격 상태 잠금):** 현재 상태가 `Attack`이면 남은 지속 시간(`_stateTimer`)에서 `deltaTime`을 차감하면서 전방 근접 타격(`CheckMeleeHit`)을 1회만 판정하고, 타이머가 `0` 이하가 되면 `CombatStance`(2.5초 유지)로 전환한 뒤 이후 입력을 차단한다.
  2. **자세 및 이동 상태 전이 (FSM 분기):** 공격 중이 아닐 때 `Down`/`Up` 키의 단발성 입력(`GetKeyDown`)을 검사해 자세 계층(`Stand` ↔ `Crouch` ↔ `Crawl`)을 한 단계씩 변경하고, 좌우 방향키 지속 입력(`GetKey`) 유무에 따라 세부 상태(`Idle` ↔ `Walk`/`Move`)와 자세별 이동 속도 배율(`1.0x` · `0.55x` · `0.3x`)을 적용한다.
  3. **스프라이트·히트박스 크기 동기화 및 지면 정렬:** 상태가 변경될 때마다 `SpriteAnimator.Play()` 내부에서 `SyncColliderSize()`를 즉시 호출해 현재 스프라이트 프레임의 가로·세로 크기를 `BoxCollider`에 덮어쓰고, `Owner.Y = _groundY - col.Height` 공식으로 캐릭터 발끝을 지면에 밀착시킨다.
* **쓰는 곳 (클래스 · 메서드):** `PlayerController.Update()`, `PlayerController.ChangeState()`, `PlayerController.AlignToGround()`, `SpriteAnimator.SyncColliderSize()`
* **시간 복잡도:** $O(1)$ (상태 전이와 타이머 차감은 상수 시간의 조건 분기로 처리되며, `SyncColliderSize()` 역시 프레임당 1~3줄의 고정 길이 문자열 배열만 순회함)
* **실제 게임과 다른 점:**
  - 상용 액션 게임에서는 공격 애니메이션의 특정 프레임 구간(선딜레이-활성 프레임-후딜레이)에만 공격 판정을 켜고 끄는 **애니메이션 이벤트(Frame Data)** 방식을 쓰지만, 본 프로젝트에서는 구현을 단순화하기 위해 `Attack` 상태 진입 후 첫 유효 충돌 프레임에서 `_hasDealtDamageThisSwing` 플래그로 1회 타격만 허용하도록 간소화했다.
  - 또한 실제 게임에서는 앉거나 엎드릴 때 천장이나 벽면 지형에 끼이는지 검사하는 **상단 충돌 체크(Ceiling Check)**가 필요하지만, 평지 횡스크롤 환경에 맞춰 지면(`_groundY`) 기준 높이 재정렬만 수행하도록 단순화했다.

#### ② (알고리즘 이름) — (무엇을 해결하나)

![알고리즘 2](images/algo-2.png)

*그림 6. (그림 설명)*

- **문제:** 
- **단계:**
  1. 
  2. 
- **쓰는 곳 (클래스 · 메서드):** 
- **시간 복잡도:** 

### 3-3. 한눈에 정리

| 이름 | 구분 | 쓰는 곳 | 시간 복잡도 | 한 줄 이유 |
| --- | --- | --- | --- | --- |
| | 자료구조 | | | |
| | 알고리즘 | | | |

---

## 4. 참고 자료

- 그림 1: (캡처한 곳 / 이미지 출처)
- (참고한 글 · 영상 · 문서)
