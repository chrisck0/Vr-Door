using System;
using UnityEngine;

public interface ISelectInteractor : IInteractor
{
    public event Action<SelectEnterEventArgs> SelectEntered;
    public event Action<SelectExitEventArgs> SelectExited;
    public ISelectInteractable SelectedInteractable { get; }
    public bool HasSelection { get; }
    public void OnSelectEntered(SelectEnterEventArgs selectEnterEventArgs);
    public void OnSelectExited(SelectExitEventArgs selectExitEventArgs);
}
