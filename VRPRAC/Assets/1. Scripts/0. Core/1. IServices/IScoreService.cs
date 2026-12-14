using System;

public interface IScoreService
{
    public int Score { get; }
    public event Action<int> OnScoreChanged;
    public void Increase(int score);
    public void Decrease(int score);
    public void AddListener(Action<int> action);
    public void RemoveListener(Action<int> action);
    public void RemoveAllListener();
}
