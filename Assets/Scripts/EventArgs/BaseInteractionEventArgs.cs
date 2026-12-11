using UnityEngine;

public abstract class BaseInteractionEventArgs
{
    public IInteractor InteractorObject { get; set; }
    public IInteractable InteractableObject { get; set; }
}
