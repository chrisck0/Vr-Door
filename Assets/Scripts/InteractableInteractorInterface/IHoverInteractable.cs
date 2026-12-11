using System;
using UnityEngine;

public interface IHoverInteractable : IInteractable
{
    public event Action<HoverEnterEventArgs> FirstHoverEntered;
    public event Action<HoverExitEventArgs> LastHoverExited;
    public event Action<HoverEnterEventArgs> HoverEntered;
    public event Action<HoverExitEventArgs> HoverExited;
    public void OnFirstHoverEntered(HoverEnterEventArgs hoverEnterEventArgs);
    public void OnLastHoverExited(HoverExitEventArgs hoverExitEventArgs);
    public void OnHoverEntered(HoverEnterEventArgs hoverEnterEventArgs);
    public void OnHoverExited(HoverExitEventArgs hoverExitEventArgs);
}
