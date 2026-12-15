using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject _portalInside;
    [SerializeField] private Camera _camera;
    [SerializeField] private Camera _oppositeCamera;
    [SerializeField] private LayerMask _transportableLayerMask;
    [SerializeField] private float _dampingRatio;

    private Camera _mainCamera;

    private void Awake() => CacheComponents();

    private void OnTriggerEnter(Collider collider)
    {
        LayerMask colliderLayerMask = 1 << collider.gameObject.layer;
        if ((colliderLayerMask & _transportableLayerMask) != 0)
        {
            Vector3 hitOffset = collider.transform.position - transform.position;
            float speed = Mathf.Abs(Vector3.Dot(_oppositeCamera.transform.forward, collider.attachedRigidbody.linearVelocity));
            Debug.Log($"{_oppositeCamera.transform.forward} {collider.transform.position}");

            collider.transform.position = _oppositeCamera.transform.position + hitOffset + _oppositeCamera.transform.forward * 1.5f;
            collider.transform.forward = new Vector3(
                _oppositeCamera.transform.forward.x,
                0f,
                _oppositeCamera.transform.forward.z
                );

            collider.attachedRigidbody.linearVelocity =
                _oppositeCamera.transform.forward * speed  * _dampingRatio;
            Debug.Log(collider.attachedRigidbody.linearVelocity);
        }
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
