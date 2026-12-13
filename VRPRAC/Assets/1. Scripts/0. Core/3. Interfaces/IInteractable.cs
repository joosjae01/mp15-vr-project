using UnityEngine;

public interface IInteractable
{
    public void Interact(IInteractor interactor);
    public void OnFocus(IInteractor interactor);
    public void OnUnFocus(IInteractor interactor);
}
