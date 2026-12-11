using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject _portalInside;
    [SerializeField] private Camera _camera;
    [SerializeField] private Camera _oppositeCamera;
    [SerializeField] private LayerMask _transportableLayerMask;
    private Camera _mainCamera;

    private void Awake() => CacheComponents();

    private void OnTriggerEnter(Collider collider)
    {
        LayerMask colliderLayerMask = 1 << collider.gameObject.layer;
        if ((colliderLayerMask & _transportableLayerMask) != 0)
        {
            collider.transform.position = _oppositeCamera.transform.position + _oppositeCamera.transform.forward * 1f;
            collider.transform.forward = new Vector3(
                _oppositeCamera.transform.forward.x,
                0f,
                _oppositeCamera.transform.forward.z
                );
        }
    }

    private void Update()
    {
        _oppositeCamera.transform.forward = _camera.transform.position - _mainCamera.transform.position;
        _oppositeCamera.transform.forward = new Vector3(
            _oppositeCamera.transform.forward.x,
            -_oppositeCamera.transform.forward.y,
            _oppositeCamera.transform.forward.z
            );
        _oppositeCamera.transform.Rotate(0f, 180f, 0f); 
    }

    public void ActivatePortal()
    {
        _portalInside.SetActive(true);
    }

    public void DeactivatePortal()
    {
        _portalInside.SetActive(false);
    }

    private void CacheComponents()
    {
        _mainCamera = Camera.main;
    }
}
