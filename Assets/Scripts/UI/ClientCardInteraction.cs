using UnityEngine;
using UnityEngine.EventSystems;

// Interfaces para detectar eventos del puntero
public class ClientCardInteraction : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    // Cambia el cursor al interactuar con la carta del cliente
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
        CursorManager.Instance.ReleaseCard();
    }
}
