using UnityEngine;
using UnityEngine.EventSystems;

public class DialogueInvoiceUIHandler : MonoBehaviour, IPointerClickHandler
{
    private float cost;

    // Lo llama el DialogueManager al instanciar el globo
    public void Init(DialogueEntry entry)
    {
        cost = entry.cost;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (cost > 0f)
        {
            EconomyManager.Instance.Add(-cost);
        }

        Destroy(gameObject);
    }
}