using UnityEngine;
using UnityEngine.UI;

public class QuitButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit(); // 어플리케이션 종료
#endif
    }

    private void BindButtonEvents()
    {
        _button.onClick.AddListener(Quit);
    }

    private void UnbindButtonEvents()
    {
        _button.onClick.AddListener(Quit);
    }
}
