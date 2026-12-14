using UnityEngine;
using UnityEngine.InputSystem;

public class MoveProvider : MonoBehaviour
{
    [SerializeField] private Transform _xrOrigin;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private InputActionReference _locomotionMoveInput;
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private float _moveSpeed;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 moveInput = _locomotionMoveInput.action.ReadValue<Vector2>();
        Vector3 moveDirection = (_cameraTransform.forward * moveInput.y + _cameraTransform.right * moveInput.x);

        _rigidbody.linearVelocity = new Vector3(
            moveDirection.x * _moveSpeed, 
            _rigidbody.linearVelocity.y, 
            moveDirection.z * _moveSpeed
            );
    }
}
