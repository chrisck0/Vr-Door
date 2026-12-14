using UnityEngine;

public class GunInteraction : MonoBehaviour
{
    [SerializeField] private GrabInteractable _interactable;
    [SerializeField] private LayerMask _targetableLayerMask;
    [SerializeField] private Portal[] _portals;
    [SerializeField] private LineRenderer _lineRenderer;
    private bool _isGrabbed => _interactable.IsGrabbed;
    private int _index;
    private Transform _targetTransform;
    private Vector3 _targetHitPosition;
    private Vector3 _targetNormal;

    private void Awake() => Init();
    private void OnEnable() => BindInteractableEvents();
    private void Update()
    {
        Raycast();
        ShowLaser();
    }

    private void OnDisable() => UnbindInteractableEvents();

    private void Raycast()
    {
        if (!_isGrabbed) return;

        Ray ray = new Ray(transform.position, transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, 10f, _targetableLayerMask))
        {
            _targetTransform = null;
            SetColor(Color.darkRed, Color.darkRed);

            return;
        }

        SetColor(Color.darkBlue, Color.darkBlue);
        _targetTransform = hit.transform;
        _targetHitPosition = hit.point;
        _targetNormal = hit.normal;
    }

    private void ShowLaser()
    {
        if (!_isGrabbed) return;

        Vector3 startPosition = _lineRenderer.transform.position;
        Vector3 endPosition = _lineRenderer.transform.position + transform.forward * 2f;

        _lineRenderer.SetPosition(0, startPosition);
        _lineRenderer.SetPosition(1, endPosition);
    }

    private void SetColor(Color startColor, Color endColor)
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(startColor, 0.0f), new GradientColorKey(endColor, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(0.7f, 0.0f), new GradientAlphaKey(0.7f, 1.0f) }
        );
        _lineRenderer.colorGradient = gradient;
    }

    private void CreatePortal()
    {
        if (_targetTransform == null) return;

        Portal portal = _portals[_index];
        portal.gameObject.SetActive(true);
        portal.transform.position = _targetHitPosition;
        portal.transform.forward = _targetNormal;

        AddIndex();

        if (IsPortalConnected())
        {
            ActivatePortals();
        }
    }

    private void AddIndex()
    {
        _index = (_index + 1) % _portals.Length;
    }

    private bool IsPortalConnected()
    {
        if (_portals[0].gameObject.activeSelf && _portals[1].gameObject.activeSelf) return true;

        return false;
    }

    private void ActivatePortals()
    {
        foreach (Portal portal in _portals)
        {
            portal.ActivatePortal();
        }
    }

    private void Init()
    {
        foreach (Portal portal in _portals)
        {
            portal.gameObject.SetActive(false);
            portal.DeactivatePortal();
        }
    }

    private void BindInteractableEvents()
    {
        _interactable.Activated += CreatePortal;
    }

    private void UnbindInteractableEvents()
    {
        _interactable.Activated -= CreatePortal;
    }
}
