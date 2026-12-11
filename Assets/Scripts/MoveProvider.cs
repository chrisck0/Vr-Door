using UnityEngine;
using UnityEngine.InputSystem;

public class MoveProvider : MonoBehaviour
{
    [SerializeField] private Transform _xrOrigin;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private InputActionReference _locomotionMoveInput;
    [SerializeField] private float _moveSpeed;

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 moveInput = _locomotionMoveInput.action.ReadValue<Vector2>();
        Vector3 moveDirection = (_cameraTransform.forward * moveInput.y + _cameraTransform.right * moveInput.x);

        _xrOrigin.position += new Vector3(moveDirection.x, 0f, moveDirection.z) * _moveSpeed * Time.deltaTime;
    }
}
