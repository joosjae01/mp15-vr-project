using System;
using UnityEngine;

public class ScoreService : MonoBehaviour, IScoreService
{
    [field:SerializeField] public IntVariable Score { get; private set; }
    [field: SerializeField] public GameEvent OnScoreChanged { get; private set;  }

    private void Start()
    {
        Score.Value = 0;
    }

    public void Decrease(int score)
    {
        Score.Value = Mathf.Max(Score.Value - score, 0);
        OnScoreChanged?.Raise();
    }

    public void Increase(int score)
    {
        Score.Value += score;
        OnScoreChanged?.Raise();
    }
}
