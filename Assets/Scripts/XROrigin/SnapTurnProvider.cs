using UnityEngine;
using UnityEngine.InputSystem;

public class SnapTurnProvider : MonoBehaviour
{
    [SerializeField] private Transform _xrOrigin;
    [SerializeField] private InputActionReference _locomotionSnapTurnInput;
    [SerializeField] private float _snapTurnAngle = 45f;
    [SerializeField] private float _debounceTime = 0.5f;

    private float _elapsedTime;

    private void Update()
    {
        ReadSnapTurnInput();
        CountTime();
    }

    private void CountTime()
    {
        if (_elapsedTime <= 0f) return;

        _elapsedTime -= Time.deltaTime;
    }

    private void SnapTurnLeft()
    {
        if (_elapsedTime > 0f) return;

        _xrOrigin.eulerAngles += new Vector3(0f, -_snapTurnAngle, 0f);
        _elapsedTime = _debounceTime;
    }

    private void SnapTurnRight()
    {
        if (_elapsedTime > 0f) return;

        _xrOrigin.eulerAngles += new Vector3(0f, _snapTurnAngle, 0f);
        _elapsedTime = _debounceTime;
    }

    private void ReadSnapTurnInput()
    {
        Vector2 input = _locomotionSnapTurnInput.action.ReadValue<Vector2>();

        if (input.x > 0.5)
        {
            SnapTurnRight();
        }
        else if (input.x < -0.5)
        {
            SnapTurnLeft();
        }
    }
}
