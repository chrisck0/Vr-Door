using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private GameObject _portalInside;
    [SerializeField] private Camera _camera;
    [SerializeField] private Camera _mainCamera;

    private void Update()
    {
        _camera.transform.rotation = _mainCamera.transform.rotation;
    }

    public void ActivatePortal()
    {
        _portalInside.SetActive(true);
    }

    public void DeactivatePortal()
    {
        _portalInside.SetActive(false);
    }
}
