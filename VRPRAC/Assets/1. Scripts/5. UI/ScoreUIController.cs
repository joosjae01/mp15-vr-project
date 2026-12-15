using TMPro;
using UnityEngine;

public class ScoreUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _timerText;
    public IntReference Score;
    public FloatReference Timer;

    public void SetText()
    {
        _scoreText.text = $"Score : {Score.Value}";
    }

    public void SetTimer()
    {
        int min = (int) Timer.Value / 60;
        int sec = (int) Timer.Value % 60;

        _timerText.text = $"{min:00} : {sec:00}";
    }
}
