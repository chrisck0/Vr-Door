using System;
using UnityEngine;

public interface IHoverInteractor : IInteractor
{
    public event Action<HoverEnterEventArgs> HoverEntered;
    public event Action<HoverExitEventArgs> HoverExited;
    public void OnHoverEntered(HoverEnterEventArgs hoverEnterEventArgs);
    public void OnHoverExited(HoverExitEventArgs hoverExitEventArgs);
}
