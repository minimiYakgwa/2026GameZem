using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonAction : MonoBehaviour, IPointerEnterHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject _selectedImage;

    private void OnEnable()
    {
        _selectedImage.SetActive(false);
    }
    public void OnDeselect(BaseEventData eventData)
    {
        _selectedImage.SetActive(false);
    }
    public void OnSelect(BaseEventData eventData)
    {
        _selectedImage.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.delta.sqrMagnitude > 0.1f)
            EventSystem.current.SetSelectedGameObject(gameObject);
    }


}
