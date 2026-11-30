## 0.3.0
- 바뀜: Update의 deltaTime = 지난 프레임에 실제로 걸린 시간 (고정 0.05 아님)
- 추가: GameBase.MaxDeltaTime(0.1초)과 ClampDeltaTime — 긴 멈춤 뒤 순간이동 방지
- 추가: FrameStats — 최근 30프레임의 평균·최댓값 (링 버퍼)
- 추가: GameBase.ShowStats — 오른쪽 위에 FPS와 작업 시간(W)
- 테스트: FrameStatsTests 6개 (모두 11개)
- 데모: ShowStats 켜기, H로 무거운 프레임 실험

## 0.3.1
- internal float GameTime(0.25){}
- Time.timescale = 0.0f;  1.0f;  2.0f;