using System;
using UnityEngine;

public interface IActivateInteractable : IInteractable
{
    public event Action Activated;
    public event Action Deactivated;
    public void OnActivated();
    public void OnDeactivated();
}
