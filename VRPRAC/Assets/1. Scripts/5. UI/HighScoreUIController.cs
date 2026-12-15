using TMPro;
using UnityEngine;

public class HighScoreUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _highScoreText;
    public IntReference HighScore;

    public void SetHighScore()
    {
        _highScoreText.text = $"HighScore\n{HighScore.Value}";
    }
}
