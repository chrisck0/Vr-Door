using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI.BodyUI;

public class NearFarInteractor : MonoBehaviour
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private InputActionReference _gripInput;
    private Transform _hoveredInteractable;
    private Transform _selectedInteractable;
    private Vector3 _controllerFrontOffset => _lineRenderer.transform.position - transform.position;
    private Vector3[] _previousPositions = new Vector3[10];
    private int _index;

    private void OnEnable()
    {
        Init();
        BindInputActions();
    }

    private void Update()
    {
        Raycast();
        ShowLaser();
    }

    private void OnDisable() => UnbindInputActions();

    private void Raycast()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, 10f, _layerMask))
        {
            SetColor(Color.red, Color.red);
            _hoveredInteractable = null;
            return;
        }

        SetColor(Color.white, Color.white);
        _hoveredInteractable = hit.collider.transform;
    }

    private void ShowLaser()
    {
        Vector3 startPosition = _lineRenderer.transform.position;
        Vector3 endPosition = _lineRenderer.transform.position + transform.forward * 2f;

        if (_hoveredInteractable != null) endPosition = _hoveredInteractable.transform.position;

        _previousPositions[_index] = endPosition;

        if (_selectedInteractable != null)
        {
            _lineRenderer.gameObject.SetActive(false);
            AddIndex();
            return;
        }
        else
        {
            _lineRenderer.gameObject.SetActive(true);
        }

        _lineRenderer.SetPosition(0, startPosition);

        int startIndex = 1;

        for (int i = startIndex; i < _lineRenderer.positionCount; i++)
        {
            Vector3 p1 = Vector3.Lerp(startPosition, Vector3.Lerp(startPosition, endPosition, 0.5f), (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex));
            Vector3 p2 = Vector3.Lerp(Vector3.Lerp(startPosition, endPosition, 0.5f), _previousPositions[(_index + 1) % _previousPositions.Length], (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex));

            _lineRenderer.SetPosition(i, Vector3.Lerp(p1, p2, (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex)));
        }

        AddIndex();
    }

    private void SetColor(Color startColor, Color endColor)
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(startColor, 0.0f), new GradientColorKey(endColor, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0.0f), new GradientAlphaKey(0.5f, 1.0f) }
        );
        _lineRenderer.colorGradient = gradient;
    }

    private void Grip(InputAction.CallbackContext context)
    {
        if (_hoveredInteractable == null) return;

        IInteractable interactable = _hoveredInteractable.GetComponent<IInteractable>();

        if (interactable == null) return;

        _hoveredInteractable.GetComponent<GrabInteractable>().Grip();
        _hoveredInteractable.SetParent(transform);
        interactable.GrabPoint.GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation);
        _hoveredInteractable.SetLocalPositionAndRotation(-localPosition + _controllerFrontOffset, localRotation);

        _selectedInteractable = _hoveredInteractable;
    }

    private void Drop(InputAction.CallbackContext context)
    {
        if (_selectedInteractable == null) return;

        _selectedInteractable.SetParent(null);
        _selectedInteractable.GetComponent<GrabInteractable>().Drop();
        _selectedInteractable = null;
    }

    private void AddIndex()
    {
        _index++;

        if (_index == _previousPositions.Length) _index = 0;
    }
    
    private void Init()
    {
        _index = 0;
        _lineRenderer.positionCount = 20;

        for (int i = 0; i < _previousPositions.Length; i++)
        {
            _previousPositions[i] = _lineRenderer.transform.position + transform.forward * 10f;
        }
    }

    private void BindInputActions()
    {
        _gripInput.action.performed += Grip;
        _gripInput.action.canceled += Drop;
    }

    private void UnbindInputActions()
    {
        _gripInput.action.performed -= Grip;
        _gripInput.action.canceled -= Drop;
    }
}
