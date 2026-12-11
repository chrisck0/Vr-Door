public class SelectExitEventArgs : BaseInteractionEventArgs
{
    public new ISelectInteractor InteractorObject
    {
        get => (ISelectInteractor)base.InteractorObject;
        set
        {
            base.InteractorObject = value;
        }
    }

    public new ISelectInteractable InteractableObject
    {
        get => (ISelectInteractable)base.InteractableObject;
        set
        {
            base.InteractableObject = value;
        }
    }

    public bool isCanceled { get; set; }
}
