using System;
using UnityEngine;

public interface ISelectInteractable : IInteractable
{
    public event Action<SelectEnterEventArgs> FirstSelectEntered;
    public event Action<SelectExitEventArgs> LastSelectExited;
    public event Action<SelectEnterEventArgs> SelectEntered;
    public event Action<SelectExitEventArgs> SelectExited;
    public Transform SelectPoint { get; }
    public void OnFirstSelectEntered(SelectEnterEventArgs selectEnterEventArgs);
    public void OnLastSelectExited(SelectExitEventArgs selectExitEventArgs);
    public void OnSelectEntered(SelectEnterEventArgs selectEnterEventArgs);
    public void OnSelectExited(SelectExitEventArgs selectExitEventArgs);
}
