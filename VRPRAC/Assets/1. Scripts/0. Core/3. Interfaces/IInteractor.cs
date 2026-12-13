using UnityEngine;

public interface IInteractor
{
    public GameObject InteractorObject { get; }
    IInteractable CurrentTarget { get; }
    public bool TryInteract();
}
