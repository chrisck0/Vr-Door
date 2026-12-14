using System;
using UnityEngine;

public interface IActivateInteractor : IInteractor
{
    public event Action Activated;
    public event Action Deactivated;
    public void OnActivated();
    public void OnDeactivated();
}
