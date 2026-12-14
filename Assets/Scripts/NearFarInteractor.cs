using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class NearFarInteractor : MonoBehaviour, IHoverInteractor, ISelectInteractor, IActivateInteractor
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private InputActionReference _gripInput;
    [SerializeField] private InputActionReference _triggerInput;
    private IHoverInteractable _hoveredInteractable;
    private ISelectInteractable _selectedInteractable;
    private IActivateInteractable _activatedInteractable;
    private Vector3 _controllerFrontOffset => _lineRenderer.transform.position - transform.position;
    private Vector3[] _previousPositions = new Vector3[10];
    private int _index;
    private HoverEnterEventArgs _hoverEnterEventArgs = new();
    private HoverExitEventArgs _hoverExitEventArgs = new();
    private SelectEnterEventArgs _selectEnterEventArgs = new();
    private SelectExitEventArgs _selectExitEventArgs = new();

    public Transform Transform => transform;
    public event Action<HoverEnterEventArgs> HoverEntered;
    public event Action<HoverExitEventArgs> HoverExited;
    public event Action<SelectEnterEventArgs> SelectEntered;
    public event Action<SelectExitEventArgs> SelectExited;
    public event Action Activated;
    public event Action Deactivated;

    public ISelectInteractable SelectedInteractable => _selectedInteractable;
    public bool HasSelection => _selectedInteractable != null;


    private void OnEnable()
    {
        Init();
        SetColor(Color.white, Color.white);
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
            if (_hoveredInteractable != null)
            {
                OnHoverExited(_hoverExitEventArgs);
                _hoveredInteractable = null;
            }

            return;
        }

        _hoveredInteractable = hit.collider.GetComponent<IHoverInteractable>();
        OnHoverEntered(_hoverEnterEventArgs);

    }

    private void ShowLaser()
    {
        Vector3 startPosition = _lineRenderer.transform.position;
        Vector3 endLocalPosition = transform.forward * 2f;

        if (_hoveredInteractable != null) endLocalPosition = _hoveredInteractable.Transform.position - startPosition;

        _previousPositions[_index] = endLocalPosition;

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
            Vector3 p1 = Vector3.Lerp(Vector3.zero, Vector3.Lerp(Vector3.zero, endLocalPosition, 0.5f), (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex));
            Vector3 p2 = Vector3.Lerp(Vector3.Lerp(Vector3.zero, endLocalPosition, 0.5f), _previousPositions[(_index + 1) % _previousPositions.Length], (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex));

            _lineRenderer.SetPosition(i, Vector3.Lerp(p1, p2, (float)(i - startIndex) / (_lineRenderer.positionCount - startIndex)) + startPosition);
        }

        AddIndex();
    }

    private void SetColor(Color startColor, Color endColor)
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(startColor, 0.0f), new GradientColorKey(endColor, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.3f, 0.0f), new GradientAlphaKey(0.1f, 1.0f) }
        );
        _lineRenderer.colorGradient = gradient;
    }

    private void GripPerformed(InputAction.CallbackContext context)
    {
        if (_hoveredInteractable == null) return;

        _selectedInteractable = _hoveredInteractable.Transform.GetComponent<ISelectInteractable>();

        if (_selectedInteractable == null) return;

        OnSelectEntered(_selectEnterEventArgs);

        _hoveredInteractable.Transform.SetParent(transform);
        _selectedInteractable.SelectPoint.GetLocalPositionAndRotation(out Vector3 localPosition, out Quaternion localRotation);
        _hoveredInteractable.Transform.SetLocalPositionAndRotation(-localPosition + _controllerFrontOffset, localRotation);
    }

    private void GripCanceled(InputAction.CallbackContext context)
    {
        if (_selectedInteractable == null) return;

        _selectedInteractable.Transform.SetParent(null);

        _selectEnterEventArgs.InteractableObject = _selectedInteractable;
        _selectEnterEventArgs.InteractorObject = this;
        _selectedInteractable.OnSelectExited(_selectExitEventArgs);

        _selectedInteractable = null;
    }

    private void TriggerPerformed(InputAction.CallbackContext context)
    {
        if (_selectedInteractable == null) return;

        _activatedInteractable = _selectedInteractable.Transform.GetComponent<IActivateInteractable>();

        if (_activatedInteractable == null) return;

        OnActivated();
    }

    private void TriggerCanceled(InputAction.CallbackContext context)
    {
        if (_activatedInteractable == null) return;

        OnDeactivated();

        _activatedInteractable = null;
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

    private void InitEventArgs(BaseInteractionEventArgs baseInteractionEventArgs, IInteractable interactable)
    {
        baseInteractionEventArgs.InteractorObject = this;
        baseInteractionEventArgs.InteractableObject = interactable;
    }

    private void BindInputActions()
    {
        _gripInput.action.performed += GripPerformed;
        // _gripInput.action.canceled += GripCanceled;
        _triggerInput.action.performed += TriggerPerformed;
        _triggerInput.action.canceled += TriggerCanceled;
    }

    private void UnbindInputActions()
    {
        _gripInput.action.performed -= GripPerformed;
        // _gripInput.action.canceled -= GripCanceled;
        _triggerInput.action.performed -= TriggerPerformed;
        _triggerInput.action.canceled -= TriggerCanceled;
    }

    public void OnHoverEntered(HoverEnterEventArgs hoverEnterEventArgs)
    {
        InitEventArgs(hoverEnterEventArgs, _hoveredInteractable);
        _hoveredInteractable.OnHoverEntered(hoverEnterEventArgs);

        SetColor(Color.blue, Color.white);

        HoverEntered?.Invoke(hoverEnterEventArgs);
    }

    public void OnHoverExited(HoverExitEventArgs hoverExitEventArgs)
    {
        InitEventArgs(hoverExitEventArgs, _hoveredInteractable);
        _hoveredInteractable.OnHoverExited(hoverExitEventArgs);

        SetColor(Color.white, Color.white);

        HoverExited?.Invoke(hoverExitEventArgs);
    }

    public void OnSelectEntered(SelectEnterEventArgs selectEnterEventArgs)
    {
        InitEventArgs(selectEnterEventArgs, _selectedInteractable);
        _selectedInteractable.OnSelectEntered(selectEnterEventArgs);

        SelectEntered?.Invoke(selectEnterEventArgs);
    }

    public void OnSelectExited(SelectExitEventArgs selectExitEventArgs)
    {
        InitEventArgs(selectExitEventArgs, _selectedInteractable);
        _selectedInteractable.OnSelectExited(selectExitEventArgs);

        SelectExited?.Invoke(selectExitEventArgs);
    }

    public void OnActivated()
    {
        _activatedInteractable.OnActivated();
        Activated?.Invoke();
    }

    public void OnDeactivated()
    {
        _activatedInteractable.OnDeactivated();
        Deactivated?.Invoke();
    }
}
