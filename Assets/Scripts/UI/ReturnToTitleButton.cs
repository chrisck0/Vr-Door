using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ReturnToTitleButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private void ReturnToTitle()
    {
        SceneManager.LoadScene(0);
    }

    private void BindButtonEvents()
    {
        _button.onClick.AddListener(ReturnToTitle);
    }

    private void UnbindButtonEvents()
    {
        _button.onClick.RemoveListener(ReturnToTitle);
    }
}
