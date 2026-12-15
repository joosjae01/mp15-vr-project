using UnityEngine;
using UnityEngine.UI;

public class TensionBarController : MonoBehaviour
{
    [SerializeField] private Image _tensionBar;
    [SerializeField] private GameObject _tensionGroup;
    public FloatReference Tension;

    private void Start() => Deactive();
    public void RefreshTension() => _tensionBar.fillAmount = Tension.Value;
    public void Active() => _tensionGroup.SetActive(true);
    public void Deactive() => _tensionGroup.SetActive(false);
}
