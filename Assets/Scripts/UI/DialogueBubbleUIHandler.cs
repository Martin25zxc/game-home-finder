using UnityEngine;
using UnityEngine.EventSystems;

public class DialogueBubbleUIHandler : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Destroy(gameObject);
    }
}