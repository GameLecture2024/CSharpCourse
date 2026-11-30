using ConsoleEngine;

namespace EngineTests;

public class FrameStatsTests
{
    [Fact]
    public void Empty_AverageIsZero()
    {
        var stats = new FrameStats();

        Assert.Equal(0f, stats.Average);
    }

    [Fact]
    public void Average_OfSamples()
    {
        var stats = new FrameStats();

        stats.Add(0.04f);
        stats.Add(0.05f);
        stats.Add(0.06f);

        Assert.Equal(0.05f, stats.Average, 0.0001f);   // 실수는 허용 오차로 비교
    }
    [Fact]
    public void WhenFull_OldestSampleIsReplaced()
    {
        var stats = new FrameStats(3);

        stats.Add(1f);
        stats.Add(2f);
        stats.Add(3f);
        stats.Add(4f);                      // 1을 덮는다 → 4, 2, 3

        Assert.Equal(3, stats.Count);
        Assert.Equal(3f, stats.Average, 0.0001f);
        Assert.Equal(4f, stats.Max);
    }

    [Theory]
    [InlineData(0.016f, 0.016f)]           // 보통 프레임은 그대로
    [InlineData(0.5f, 0.1f)]               // 긴 멈춤은 상한으로
    [InlineData(-0.01f, 0f)]               // 음수는 0으로
    public void ClampDeltaTime_LimitsRange(float measured, float expected)
    {
        Assert.Equal(expected, GameBase.ClampDeltaTime(measured), 0.0001f);
    }
}