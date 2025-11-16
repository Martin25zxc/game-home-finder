using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class UIDragCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private Canvas canvas;
    private Collider2D lastHouse;
    private Vector3 initialPosition;
    private GameObject card;
    GameObject spriteBody;
    Camera mainCamera;
    GameObject parent;
    void Awake()
    {

        rectTransform = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();
        parent = transform.parent.gameObject;
        card = transform.Find("card").gameObject;
        spriteBody = transform.Find("SpriteBody").gameObject;
        mainCamera = Camera.main;
    }

    void Update()
    {
        spriteBody.transform.localScale = 5 / mainCamera.orthographicSize * new Vector3(50, 50, 50);
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
        card.SetActive(false);
    }


    public void OnDrag(PointerEventData eventData)
    {
        transform.SetParent(canvas.transform);
        transform.position = Input.mousePosition;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2 screenPosition = eventData.position;

        Vector2 worldPoint = Camera.main.ScreenToWorldPoint(screenPosition);

        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        if (hit.collider != null && hit.collider.CompareTag("House"))
        {
            Debug.Log("La tarjeta fue soltada sobre el una casa: " + hit.collider.gameObject.name);
            HandleObjectHit(hit.collider.gameObject);
        }
        else
        {
            Debug.Log("Soltada fuera de las casas.");
            transform.SetParent(parent.transform);
            card.SetActive(true);
        }
    }
    private void HandleObjectHit(GameObject targetObject)
    {
        float matchResult = 0f;
        AnalyseHouse analyseHouse = GetComponent<AnalyseHouse>();
        if (analyseHouse != null)
        {
            matchResult = analyseHouse.onClientMoved(targetObject.GetComponent<Collider2D>());
        }

        if (matchResult > 0f)
        {
            HouseManager houseManager = targetObject.GetComponent<HouseManager>();
            houseManager.OccupyHouse();
            var houseData = houseManager.houseData;

            EconomyManager.Instance.Add(houseData.price * 0.1f);
            StatsManager.Instance.ApplySaleOutcome(0.08f, 0.07f, 0.05f);
            DialogueManager.Instance.ShowRandomFromGroup(DialogueGroup.ClienteAsignado);

            var timer = GetComponent<timerDemo>();
            if (timer != null)
            {
                timer.CompleteAssignmentAndDispose();
            }

            if (spriteBody != null) spriteBody.SetActive(false);
            Destroy(gameObject);
        }
    }
}