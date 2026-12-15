using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameStartButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private void OnEnable() => BindButtonEvents();
    private void OnDisable() => UnbindButtonEvents();

    private void GameStart()
    {
        SceneManager.LoadScene(1);
    }

    private void BindButtonEvents()
    {
        _button.onClick.AddListener(GameStart);
    }

    private void UnbindButtonEvents()
    {
        _button.onClick.AddListener(GameStart);
    }
}
