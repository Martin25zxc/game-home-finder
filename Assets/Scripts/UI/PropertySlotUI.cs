using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PropertySlotUI : MonoBehaviour, IDropHandler
{
    [Header("UI")]
    [SerializeField] private TMP_Text infoText;
    [SerializeField] private Image highlight;

    [Header("Datos de la vivienda")]
    public int price = 120000;
    public int rooms = 3;
    public bool allowsPets = true;

    [Header("Asignación embebida")]
    public Transform clientsPool;           // Grid de clientes
    public GameObject assignmentTagRoot;    // Panel del tag 
    public TMP_Text assignmentLabel;        // Texto del tag
    public Button unassignButton;           // Botón X del tag

    private ClientCardUI _assignedClient;

    void Awake()
    {
        if (assignmentTagRoot) assignmentTagRoot.SetActive(false);
        if (highlight) highlight.enabled = false;

        if (unassignButton)
        {
            unassignButton.onClick.RemoveAllListeners();
            unassignButton.onClick.AddListener(UnassignClient);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        var go = DragHandler.objBeingDragged;
        if (!go) return;

        var client = go.GetComponent<ClientCardUI>();
        var drag = go.GetComponent<DragHandler>();
        if (!client || !drag) return;

        if (_assignedClient != null) return;

        bool ok = (client.maxBudget >= price) && (rooms >= client.minRooms);
        if (!ok)
        {
            drag.ReturnToOrigin();
            return;
        }

        // Aceptar
        drag.MarkDropAccepted();
        drag.ConsumeAndHide(); // ya deja blocksRaycasts=true antes de ocultar

        _assignedClient = client;
        assignmentTagRoot.SetActive(true);
        assignmentLabel.text = $"{client.displayName}";


        assignmentTagRoot.transform.SetAsLastSibling();
    }

    private void UnassignClient()
    {
        if (_assignedClient == null) return;

        _assignedClient.gameObject.SetActive(true);
        _assignedClient.transform.SetParent(clientsPool, false);

        // por si acaso, garantizamos estado sano
        var cg = _assignedClient.GetComponent<CanvasGroup>();
        if (cg) { cg.blocksRaycasts = true; cg.alpha = 1f; }

        assignmentTagRoot.SetActive(false);
        _assignedClient = null;

        if (infoText) infoText.text = $"${price:n0} — {rooms} ambientes";
    }

}
