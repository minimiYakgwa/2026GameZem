using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CommandButtonAction : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private Image _selectedImage;
    [SerializeField] private TextMeshProUGUI _text;
    private Color _selectedColor = Color.black;
    private Color _deselectedColor = Color.white;

    private void OnEnable()
    {
        _selectedImage.color = _deselectedColor;
        _text.color = _selectedColor;
    }
    public void OnDeselect(BaseEventData eventData)
    {
        _selectedImage.color = _deselectedColor;
        _text.color = _selectedColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.delta.sqrMagnitude > 0.1f)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        _selectedImage.color = _selectedColor;
        _text.color = _deselectedColor;

    }
}


