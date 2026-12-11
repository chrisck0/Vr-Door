using UnityEngine;

public class GrabInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform _grabPoint;
    private Rigidbody _rigidbody;
    private bool _useGravity;
    private bool _isKinematic;

    public Transform GrabPoint => _grabPoint;

    private void Awake() => CacheComponents();

    public void Grip()
    {
        _useGravity = _rigidbody.useGravity;
        _isKinematic = _rigidbody.isKinematic;

        if (_useGravity) _rigidbody.useGravity = false;
        if (!_isKinematic) _rigidbody.isKinematic = true;
    }

    public void Drop()
    {
        _rigidbody.useGravity = _useGravity;
        _rigidbody.isKinematic = _isKinematic;
    }

    private void CacheComponents()
    {
        if (_grabPoint == null) _grabPoint = transform;
        _rigidbody = GetComponent<Rigidbody>();
    }
}
