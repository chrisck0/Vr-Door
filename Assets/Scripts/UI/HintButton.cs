using UnityEngine;
using UnityEngine.UI;

public class HintButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _hint;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private void ShowHint()
    {
        _hint.SetActive(true);
        gameObject.SetActive(false);
    }

    private void BindButtonEvents()
    {
        _button.onClick.AddListener(ShowHint);
    }

    private void UnbindButtonEvents()
    {
        _button.onClick.RemoveListener(ShowHint);
    }
}
