# PlatformerGame (ConsoleEngine 기반)

게임 분석 문서의 클래스 설계와 알고리즘(50ms 코요테 타임, 100ms 점프 입력 버퍼링, AABB 충돌 판정)을 반영한 C# 콘솔 플랫포머 게임 소스 코드입니다.

## 포함된 파일
- `Interfaces.cs`: `IUpdatable`, `ICollidable`, `ICoyoteJumpable`
- `StructsAndEnums.cs`: `Vector2`, `RectF`, `GameState`
- `GameObject.cs`: `GameObject`, `MovableEntity` 추상 클래스
- `Entities.cs`: `Platform`, `MovingPlatform`, `Trap`, `Item`, `Goal`, `Enemy`
- `Player.cs`: 코요테 타임 및 점프 버퍼링이 구현된 `Player`
- `CameraAndInput.cs`: `Camera`, `InputManager`
- `PlatformerGameApp.cs`: `GameBase`를 상속한 메인 게임 루프 및 AABB 물리 충돌 처리
- `Program.cs` / `PlatformerGame.csproj`: 실행 진입점 및 프로젝트 파일

## 실행 방법
기존 `ConsoleEngine` 프로젝트의 `GameBase`, `Screen`, `InputState`, `KeyMap`, `FrameStats` 파일과 함께 빌드하여 실행합니다.
