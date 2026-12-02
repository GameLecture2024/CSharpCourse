using ConsoleEngine;

// 데모: 엔진 v0.5.0 — 타이틀 → 플레이 → 결과, P로 일시정지, S로 상점
var game = new SceneGame(Arena.Width, Arena.Height, new TitleScene());
game.ShowStats = true;
game.Run();
