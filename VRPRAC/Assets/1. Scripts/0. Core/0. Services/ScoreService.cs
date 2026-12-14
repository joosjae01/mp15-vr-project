using System;

public class ScoreService : IScoreService
{
    public int Score { get; private set; }

    public ScoreService(int score) => Score = score;
    public event Action<int> OnScoreChanged;

    public void Decrease(int score)
    {
        if ((Score - score) >= 0)
        {
            Score -= score;
        }
        else
        {
            Score = 0;
        }
        
        OnScoreChanged?.Invoke(Score);
    }

    public void Increase(int score)
    {
        Score += score;
        OnScoreChanged?.Invoke(Score);
    }

    public void AddListener(Action<int> action) => OnScoreChanged += action;
    public void RemoveListener(Action<int> action) => OnScoreChanged -= action;
    public void RemoveAllListener() => OnScoreChanged = null;
}
