using System;
using UnityEngine;
using UnityEngine.UI;

public class XRButton : MonoBehaviour
{
    [SerializeField] private Button _button;

    private Color _baseColor = new Color(0f, 0f, 0f, 0.7f);
    private Color _hoverColor = new Color(0f, 0f, 0f, 0.9f);
    private Color _selectColor = new Color(0f, 0f, 0f, 1f);
    private bool _isHovered;
    private bool _isSelected;

    public Transform Transform => transform;

    private void Awake() => _button.image.color = _baseColor; 

    public void OnHoverEntered()
    {
        _isHovered = true;
        if (!_isSelected)
        {
            _button.image.color = _hoverColor;
        }
    }

    public void OnHoverExited()
    {
        _isHovered = false;
        if (!_isSelected)
        {
            _button.image.color = _baseColor;
        }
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
            _button.image.color = _baseColor;
        }
    }
}
