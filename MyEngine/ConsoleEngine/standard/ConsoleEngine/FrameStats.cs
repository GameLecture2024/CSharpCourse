namespace ConsoleEngine;

/// <summary>최근 샘플 N개(초)의 평균과 최댓값. 프레임 시간 통계에 쓴다. (v0.3.0)</summary>
public class FrameStats
{
    private readonly float[] _samples;
    private int _next;     // 다음에 쓸 자리 (끝까지 가면 0으로 돌아간다)
    private int _count;    // 채운 개수 (최대 _samples.Length)

    public FrameStats(int capacity = 30)
    {
        _samples = new float[capacity];
    }

    public int Count
    {
        get { return _count; }
    }

    public void Add(float seconds)
    {
        _samples[_next] = seconds;
        _next = (_next + 1) % _samples.Length;   // 가장 오래된 칸을 덮는다
        if (_count < _samples.Length) _count++;
    }
    public float Average
    {
        get
        {
            if (_count == 0) return 0f;
            float sum = 0f;
            for (int i = 0; i < _count; i++) sum += _samples[i];
            return sum / _count;
        }
    }

    public float Max
    {
        get
        {
            float max = 0f;
            for (int i = 0; i < _count; i++)
                if (_samples[i] > max) max = _samples[i];
            return max;
        }
    }
}