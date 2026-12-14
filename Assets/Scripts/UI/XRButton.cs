using System;
using UnityEngine;
using UnityEngine.UI;

public class XRButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private Color _hoverColor = Color.gray9;
    private Color _selectColor = Color.gray5;
    private bool _isHovered;
    private bool _isSelected;

    public Transform Transform => transform;

    public void OnHoverEntered()
    {
        _isHovered = true;
        _button.image.color = _hoverColor;
    }

    public void OnHoverExited()
    {
        _isHovered = false;
        _button.image.color = Color.white;
    }

    public void OnSelectEntered()
    {
        _isSelected = true;
        _button.image.color = _selectColor;
    }

    public void OnSelectExited()
    {
        _isSelected = false;

        if (_isHovered)
        {
            _button.image.color = _hoverColor;
            _button.onClick.Invoke();
        }
        else
        {
            _button.image.color = Color.white;
        }
    }
}
