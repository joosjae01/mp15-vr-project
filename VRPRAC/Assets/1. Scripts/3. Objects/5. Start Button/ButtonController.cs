using UnityEngine;

public class ButtonController : MonoBehaviour, IInteractable
{
    [SerializeField] private Outline _outline;

    public IntVariable Score;
    public GameEvent OnButtonPressed;
    public GameEvent OnScoreChanged;
    public IInteractor Interactor { get; private set; }
    public GameObject GameObject => gameObject;

    public void Interact(IInteractor interactor)
    {
        OnButtonPressed?.Raise();
        OnScoreChanged?.Raise();
        Debug.Log($"{name} : Button Pressed");
        DeactiveButton();
    }

    public void ActiveButton()
    {
        gameObject.SetActive(true);
    }

    public void DeactiveButton()
    {
        gameObject.SetActive(false);
        Score.Value = 0;
    }

    public void OnFocus(IInteractor interactor)
    {
        _outline.enabled = true;
    }

    public void OnUnFocus(IInteractor interactor)
    {
        _outline.enabled = false;
    }
}
