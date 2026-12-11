public class HoverEnterEventArgs : BaseInteractionEventArgs
{
    public new IHoverInteractor InteractorObject
    {
        get => (IHoverInteractor)base.InteractorObject;
        set
        {
            base.InteractorObject = value;
        }
    }

    public new IHoverInteractable InteractableObject
    {
        get => (IHoverInteractable)base.InteractableObject;
        set
        {
            base.InteractableObject = value;
        }
    }
}
