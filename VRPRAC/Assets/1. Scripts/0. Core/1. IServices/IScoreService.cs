using System;

public interface IScoreService
{
    public IntVariable Score { get; }
    public IntVariable HighScore { get; }
    public GameEvent OnScoreChanged { get; }
    public void Increase(int score);
    public void Decrease(int score);
}
