using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(UnityEngine.UI.Graphic))]
public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public static GameObject objBeingDragged;

    private RectTransform rt;
    private CanvasGroup cg;
    private Canvas parentCanvas;

    private Transform startParent;
    private int startSibling;
    private Vector3 startPos;

    private bool dropAccepted;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        cg = GetComponent<CanvasGroup>();
        parentCanvas = GetComponentInParent<Canvas>();

        cg.blocksRaycasts = true;
        cg.alpha = 1f;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        objBeingDragged = gameObject;
        dropAccepted = false;

        startParent = transform.parent;
        startSibling = transform.GetSiblingIndex();
        startPos = rt.position;

        transform.SetParent(parentCanvas.transform, true);
        cg.blocksRaycasts = false;

        SetToPointer(e);
    }

    public void OnDrag(PointerEventData e) => SetToPointer(e);

    public void OnEndDrag(PointerEventData e)
    {
        objBeingDragged = null;

        if (!dropAccepted)
            ReturnToOrigin();

        cg.blocksRaycasts = true;
        cg.alpha = 1f;
    }

    private void SetToPointer(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.transform as RectTransform, e.position, parentCanvas.worldCamera, out var lp);
        rt.localPosition = lp;
    }

    public void ReturnToOrigin()
    {
        transform.SetParent(startParent, true);
        transform.SetSiblingIndex(startSibling);
        rt.position = startPos;
        cg.blocksRaycasts = true;
        cg.alpha = 1f;
    }
    public void MarkDropAccepted() { dropAccepted = true; }

    public void ConsumeAndHide()
    {
        dropAccepted = true;
        cg.blocksRaycasts = true;
        cg.alpha = 1f;
        gameObject.SetActive(false);
    }
}
