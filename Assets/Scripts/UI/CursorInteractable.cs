using UnityEngine;

using UnityEngine.EventSystems;

public class CursorInteractable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        CursorManager.Instance.SetUI();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorManager.Instance.SetDefault();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        CursorManager.Instance.SetUIClick();
        SFXManager.Instance.PlaySFX("click");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        CursorManager.Instance.SetUI();
    }
}
