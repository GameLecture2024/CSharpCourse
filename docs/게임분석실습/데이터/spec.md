# 게임 레벨 밸런스 및 플레이타임 명세서 (spec.md)

## 1. 개요 및 설계 목표
* **대상 환경:** C# .NET 9.0 콘솔 애플리케이션 (문자 셀 기반 2D 그리드 플랫포머)
* **총 목표 플레이 타임:** 정확히 **300.0초 (5분 00초)**
* **시간 산정 기준:** 실수 및 사망 없이 한 번에 출구(`ExitCell`)까지 도달하는 **순수 클리어 타임(Ideal Run)** 기준
* **스테이지 구성:** 총 5개 스테이지, 후반부로 갈수록 플레이 타임이 가파르게 증가하는 **후반 집중형(Late-Heavy Progressive)** 곡선 적용
* **플레이 템포:** 속도감 위주의 런앤점프(Run & Jump) 구조 (**순수 이동 80% + 장애물·점프 지연 20%**)

---

## 2. C# .NET 9.0 물리 및 그리드 기준 수치
콘솔 화면의 1문자(1 Column × 1 Row)를 **1 Cell** 단위로 정의하며, 고정 틱(Fixed Timestep) 루프를 기준으로 물리량을 계산합니다.

| 파라미터 항목 | JSON 키 경로 | 설정 값 | 설명 |
| :--- | :--- | :--- | :--- |
| **틱 레이트 (Tick Rate)** | `runtimeEnvironment.tickRateHz` | `20 Hz` | 초당 20프레임 업데이트 (`50ms` 간격) |
| **수평 이동 속도** | `playerPhysics.horizontalSpeedCellsPerSecond` | `10.0 cells/s` | 1초당 콘솔 가로 10칸 이동 (`0.5 cells/tick`) |
| **순수 이동 비율** | `tempoProfile.pureMovementRatio` | `0.80` (80%) | 전체 목표 시간 중 수평 전진에 소요되는 시간 비율 |
| **장애물 지연 비율** | `tempoProfile.obstacleDelayRatio` | `0.20` (20%) | 점프 체공, 회피, 발판 대기 등에 소요되는 지연 비율 |
| **평균 점프 지연 시간** | `playerPhysics.averageJumpDetourDelaySeconds` | `0.5 s` | 장애물 1개당 발생하는 평균 수직 우회/감속 시간 |
| **최대 점프 높이** | `playerPhysics.jumpApexHeightCells` | `4 cells` | 콘솔 세로 4칸 높이까지 도약 가능 |

---

## 3. 스테이지별 밸런스 데이터 테이블
각 스테이지의 맵 가로 길이(`mapWidthCells`)는 **[목표 시간 × 0.80 × 초당 이동 속도(10 cells/s)]** 공식을 통해 역산하여 확정되었습니다.

| 스테이지 | 난이도 | 목표 시간 (초) | 순수 이동 (80%) | 장애물 지연 (20%) | 맵 가로 길이 (Cells) | 출구 X좌표 | 장애물 수 (개) | 평균 장애물 간격 |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Stage 1** | Tutorial | **30.0s** | 24.0s | 6.0s | **240** | `239` | 12 | 20.0 cells |
| **Stage 2** | Easy | **40.0s** | 32.0s | 8.0s | **320** | `319` | 16 | 20.0 cells |
| **Stage 3** | Normal | **55.0s** | 44.0s | 11.0s | **440** | `439` | 22 | 20.0 cells |
| **Stage 4** | Hard | **75.0s** | 60.0s | 15.0s | **600** | `599` | 30 | 20.0 cells |
| **Stage 5** | Expert | **100.0s** | 80.0s | 20.0s | **800** | `799` | 40 | 20.0 cells |
| **합계** | **5 Stages** | **300.0s** | **240.0s** | **60.0s** | **2,400** | - | **120** | **20.0 cells** |

---

## 4. 시간 측정 및 5분(300초) 확정 검증 로직
게임 내에서는 **옵션 A (스테이지별 컷오프 + 전체 누적 타이머)** 방식을 사용하여 플레이 타임을 측정하고 검증합니다.

1. **스테이지별 측정 (`Stopwatch`):**
   * 스테이지 시작(`spawnCoordinate`) 시 `System.Diagnostics.Stopwatch`를 시작하고, 플레이어 좌표가 출구(`exitCoordinate`)와 일치하는 순간 정지합니다.
   * 측정된 경과 시간(`Elapsed.TotalSeconds`)이 해당 스테이지의 `targetClearTimeSeconds` 이하일 경우, 잔여 시간 1초당 `100점`의 스피드 보너스를 부여합니다.
   * 제한 시간 초과로 인한 강제 게임 오버는 발생하지 않으며(`overtimePenaltyAllowed: false`), 모든 스테이지 완주 시 누적 클리어 타임을 최종 기록으로 표시합니다.
2. **5분(300초) 확정 수학적 검증 공식:**
   $$T_{\text{total}} = \sum_{i=1}^{5} \left( \frac{\text{MapWidthCells}_i}{\text{Speed}_{\text{horizontal}}} + (\text{ObstacleCount}_i \times \text{Delay}_{\text{obstacle}}) \right)$$
   * **수평 이동 합계:** $\frac{240 + 320 + 440 + 600 + 800}{10.0} = \frac{2,400}{10.0} = 240.0\text{초}$
   * **장애물 지연 합계:** $(12 + 16 + 22 + 30 + 40) \times 0.5 = 120 \times 0.5 = 60.0\text{초}$
   * **최종 확정 플레이 타임:** $240.0\text{초} + 60.0\text{초} = \mathbf{300.0\text{초 (5분 00초)}}$

---

## 5. C# .NET 9.0 JSON 역직렬화 및 타이머 구현 예시
`platformer_balance.json` 파일을 로드하여 스테이지 출구 도달 시간을 측정하는 C# 코드 구조입니다.

```csharp
using System.Diagnostics;
using System.Text.Json;

public record BalanceConfig(
    string SchemaVersion,
    string GameTitle,
    List<StageConfig> Stages
);

public record StageConfig(
    int StageId,
    string StageName,
    double TargetClearTimeSeconds,
    GridMetrics GridMetrics
);

public record GridMetrics(
    int MapWidthCells,
    int MapHeightCells,
    Coordinate SpawnCoordinate,
    Coordinate ExitCoordinate
);

public record Coordinate(int X, int Y);

// 스테이지 타이머 측정 예시
public class StageTimerService
{
    public double MeasureStageRun(StageConfig stage, Func<bool> updateFrameAndCheckExit)
    {
        var sw = Stopwatch.StartNew();
        while (!updateFrameAndCheckExit())
        {
            Thread.Sleep(50); // 20 Hz 고정 틱 유지
        }
        sw.Stop();

        double elapsed = sw.Elapsed.TotalSeconds;
        double remaining = Math.Max(0, stage.TargetClearTimeSeconds - elapsed);
        int timeBonus = (int)(remaining * 100);

        Console.WriteLine($"[{stage.StageName}] 클리어 시간: {elapsed:F2}s / 목표: {stage.TargetClearTimeSeconds:F1}s (보너스: +{timeBonus}점)");
        return elapsed;
    }
}
```
