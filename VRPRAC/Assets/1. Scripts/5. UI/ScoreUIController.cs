using TMPro;
using UnityEngine;

public class ScoreUIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    public IntReference Score;

    public void SetText()
    {
        _scoreText.text = $"Score : {Score.Value}";
    }
}
