using UnityEngine;

using UnityEngine.EventSystems;

public class CursorInteractable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        CursorManager.Instance.SetCardHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorManager.Instance.SetDefault();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        CursorManager.Instance.SetCardGrab();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        CursorManager.Instance.SetDefault();
    }
}
