using UnityEngine;

public interface IInteractable
{
    public IInteractor Interactor { get; }
    public GameObject GameObject { get; }
    public void Interact(IInteractor interactor);
    public void OnFocus(IInteractor interactor);
    public void OnUnFocus(IInteractor interactor);
}
