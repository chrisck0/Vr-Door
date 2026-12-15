using System;
using UnityEngine;

public class GrabInteractable : MonoBehaviour, IHoverInteractable, ISelectInteractable, IActivateInteractable
{
    [SerializeField] private Transform _grabPoint;
    private Rigidbody _rigidbody;
    private Collider _collider;
    private bool _useGravity;
    private bool _isKinematic;
    private bool _isGrabbed;

    public Transform Transform => transform;
    public event Action<HoverEnterEventArgs> FirstHoverEntered;
    public event Action<HoverExitEventArgs> LastHoverExited;
    public event Action<HoverEnterEventArgs> HoverEntered;
    public event Action<HoverExitEventArgs> HoverExited;
    public event Action<SelectEnterEventArgs> FirstSelectEntered;
    public event Action<SelectExitEventArgs> LastSelectExited;
    public event Action<SelectEnterEventArgs> SelectEntered;
    public event Action<SelectExitEventArgs> SelectExited;
    public event Action Activated;
    public event Action Deactivated;

    public Transform SelectPoint => _grabPoint;
    public bool IsGrabbed => _isGrabbed;

    private void Awake() => CacheComponents();

    private void CacheComponents()
    {
        if (_grabPoint == null) _grabPoint = transform;
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
    }

    public void OnFirstHoverEntered(HoverEnterEventArgs hoverEnterEventArgs)
    {
        FirstHoverEntered?.Invoke(hoverEnterEventArgs);
    }

    public void OnLastHoverExited(HoverExitEventArgs hoverExitEventArgs)
    {
        LastHoverExited?.Invoke(hoverExitEventArgs);
    }

    public void OnHoverEntered(HoverEnterEventArgs hoverEnterEventArgs)
    {
        HoverEntered?.Invoke(hoverEnterEventArgs);
    }

    public void OnHoverExited(HoverExitEventArgs hoverExitEventArgs)
    {
        HoverExited?.Invoke(hoverExitEventArgs);
    }

    public void OnFirstSelectEntered(SelectEnterEventArgs selectEnterEventArgs)
    {
        OnSelectEntered();

        FirstSelectEntered?.Invoke(selectEnterEventArgs);
    }

    public void OnLastSelectExited(SelectExitEventArgs selectExitEventArgs)
    {
        OnSelectExited();

        LastSelectExited?.Invoke(selectExitEventArgs);
    }

    public void OnSelectEntered(SelectEnterEventArgs selectEnterEventArgs)
    {
        if (_isGrabbed) return;

        _isGrabbed = true;
        _collider.enabled = false;
        OnFirstSelectEntered(selectEnterEventArgs);
        SelectEntered?.Invoke(selectEnterEventArgs);
    }

    public void OnSelectExited(SelectExitEventArgs selectExitEventArgs)
    {
        if (!_isGrabbed) return;

        _isGrabbed = false;
        _collider.enabled = true;
        OnLastSelectExited(selectExitEventArgs);
        SelectExited?.Invoke(selectExitEventArgs);
    }

    public void OnSelectEntered()
    {
        _useGravity = _rigidbody.useGravity;
        _isKinematic = _rigidbody.isKinematic;

        if (_useGravity) _rigidbody.useGravity = false;
        if (!_isKinematic) _rigidbody.isKinematic = true;
    }

    public void OnSelectExited()
    {
        _rigidbody.useGravity = _useGravity;
        _rigidbody.isKinematic = _isKinematic;
    }

    public void OnActivated()
    {
        Activated?.Invoke();
    }

    public void OnDeactivated()
    {
        Deactivated?.Invoke();
    }
}
