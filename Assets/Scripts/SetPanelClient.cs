using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SetPanelClient : MonoBehaviour
{
    private TextMeshProUGUI clientNameText;
    private TextMeshProUGUI budgetText;
    private TextMeshProUGUI busText;
    private TextMeshProUGUI roomsText;
    private Image carImage;
    private Image petsImage;
    private Image gardenImage;
    private Image busImage;
    [SerializeField] private ClientData clientData;
    
    public void SetClientData(ClientData value) { clientData = value; }
    
    void Start()
    {
        clientNameText = transform.Find("client").GetComponentInChildren<TextMeshProUGUI>();
        budgetText = transform.Find("budget").GetComponentInChildren<TextMeshProUGUI>();
        busText = transform.Find("bus").GetComponentInChildren<TextMeshProUGUI>();
        roomsText = transform.Find("rooms").GetComponentInChildren<TextMeshProUGUI>();
        carImage = transform.Find("garage").GetComponentInChildren<Image>();
        petsImage = transform.Find("pets").GetComponentInChildren<Image>();
        gardenImage = transform.Find("garden").GetComponentInChildren<Image>();
        busImage = transform.Find("bus").GetComponentInChildren<Image>();
        SetDetails();
    }

    void SetDetails()
    {
        clientNameText.text = clientData.clientName;
        budgetText.text = "$ " + clientData.budget.ToString();
        busText.text = clientData.distanceToTransportation.HasValue ? clientData.distanceToTransportation.Value + " km" : "";
        roomsText.text = clientData.minRooms.ToString();
        if (!clientData.needsGarage)
        {
            carImage.color = Color.black;
        }
        if (!clientData.hasPets)
        {
            petsImage.color = Color.black;
        }
        if (!clientData.wantsGarden)
        {
            gardenImage.color = Color.black;
        }
        if (!clientData.distanceToTransportation.HasValue)
        {
            busImage.color = Color.black;
        }
    }
}
