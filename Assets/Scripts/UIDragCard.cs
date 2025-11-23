using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class UIDragCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] GameObject prefabMatchCard;

   

    private RectTransform rectTransform;
    private Canvas canvas;
    private Collider2D lastHouse;
    private Vector3 initialPosition;
    private GameObject card;
    GameObject spriteBody;
    Camera mainCamera;
    GameObject parent;
    ConfirmationPanelManager confirmationPanelManager;
    RaycastHit2D hit;


    private FaceManager faceManager;


    void Awake()
    {

        rectTransform = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();
        parent = transform.parent.gameObject;
        card = transform.Find("card").gameObject;
        spriteBody = transform.Find("SpriteBody").gameObject;
        mainCamera = Camera.main;
        confirmationPanelManager = transform.GetComponent<ConfirmationPanelManager>();

        faceManager = FindFirstObjectByType<FaceManager>();
        if (faceManager == null)
        {
            Debug.Log("Face manager not found");
        }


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

        hit = Physics2D.Raycast(worldPoint, Vector2.zero);

        if (hit.collider != null && hit.collider.CompareTag("House"))
        {
            Debug.Log("La tarjeta fue soltada sobre el una casa: " + hit.collider.gameObject.name);
            confirmationPanelManager.ShowPanel(hit.collider.gameObject);
        }
        else
        {
            Debug.Log("Soltada fuera de las casas.");
            houseRejected();
        }
    }

    public void houseAccepted()
    {
        HandleObjectHit(hit.collider.gameObject);
        confirmationPanelManager.HidePanel();

    }
    public void houseRejected()
    {
        transform.SetParent(parent.transform);
        card.SetActive(true);
        confirmationPanelManager.HidePanel();
        hit = default;
    }
    private void HandleObjectHit(GameObject targetObject)
    {
        float matchResult = 0f;
        AnalyseHouse analyseHouse = GetComponent<AnalyseHouse>();
        Dictionary<string, float> matchValues;
        if (analyseHouse != null)
        {
            matchResult = analyseHouse.onClientMoved(targetObject.GetComponent<Collider2D>());
            matchValues = AnalizerMatch.GetValuesMatch(analyseHouse.clientData, targetObject.GetComponent<HouseManager>().houseData);
            GameObject matchCard = Instantiate(prefabMatchCard, canvas.transform);
            matchCard.transform.position = transform.position;
            CardFeedbakManager cardFeedbakManager = matchCard.GetComponent<CardFeedbakManager>();
            cardFeedbakManager.SetMatchValues(matchValues);
        }


        var clientTimer = GetComponent<timerDemo>();
        if (matchResult > 0f)
        {
            HouseManager houseManager = targetObject.GetComponent<HouseManager>();
            houseManager.OccupyHouse();
            var houseData = houseManager.houseData;

            EconomyManager.Instance.Add(houseData.price * 0.1f);

            // Antes del nerf 0.08f, 0.07f, 0.05f
            var prestigeGain = 0.03f * matchResult;
            var bossApprovalGain = 0.02f * matchResult;
            var financeGain = 0.01f * matchResult;

            StatsManager.Instance.ApplySaleOutcome(prestigeGain, bossApprovalGain, financeGain);
            DialogueManager.Instance.ShowRandomFromGroup(DialogueGroup.ClienteAsignado);

            var gameCountdownTimer = FindFirstObjectByType<GameCountdownTimer>();

            if (gameCountdownTimer != null)
            {
                float before = gameCountdownTimer.GetRemainingTime();
                var extraTime = 5f + StatsManager.Instance.GetPercent01(StatType.FinancialHealth) * 5f;
                gameCountdownTimer.AddTime(extraTime);
                float after = gameCountdownTimer.GetRemainingTime();

                if (TimeDisplay.Instance != null)
                    TimeDisplay.Instance.AnimateAddTime(before, after);
            }

            if (clientTimer != null)
            {
                clientTimer.CompleteAssignmentAndDispose();
            }

            if (spriteBody != null) spriteBody.SetActive(false);

            // Reacción feliz
            faceManager.ExpressionSmile();
            // Sonido de dinero
            SFXManager.Instance.PlaySFX("cash");
           
            // Animaciones de dinero y tiempo extra
            houseManager.AddMoneyAnimation();
            houseManager.AddTimeAnimation();
            
            // Destruir tarjeta
            Destroy(gameObject);
        }
        else
        {
            faceManager.ExpressionShock();
            clientTimer.PenalyForMatchError();
            transform.SetParent(parent.transform);
            card.SetActive(true);
        }
    }
}