using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SetPanelClient : MonoBehaviour
{
    private TextMeshProUGUI clientNameText;
    private TextMeshProUGUI budgetText;
    private TextMeshProUGUI busText;
    private TextMeshProUGUI roomsText;
    private GameObject card;
    private Image carImage;
    private Image petsImage;
    private Image gardenImage;
    private Image busImage;
    private Image schoolImage;
    [SerializeField] private ClientData clientData;

    public void SetClientData(ClientData value) { clientData = value; }

    void Start()
    {
        card = transform.Find("card").gameObject;
        clientNameText = card.transform.Find("client").GetComponentInChildren<TextMeshProUGUI>();
        budgetText = card.transform.Find("budget").GetComponentInChildren<TextMeshProUGUI>();
        busText = card.transform.Find("bus").GetComponentInChildren<TextMeshProUGUI>();
        roomsText = card.transform.Find("rooms").GetComponentInChildren<TextMeshProUGUI>();
        carImage = card.transform.Find("garage").GetComponentInChildren<Image>();
        petsImage = card.transform.Find("pets").GetComponentInChildren<Image>();
        gardenImage = card.transform.Find("garden").GetComponentInChildren<Image>();
        busImage = card.transform.Find("bus").GetComponentInChildren<Image>();
        schoolImage = card.transform.Find("school").GetComponentInChildren<Image>();
        SetDetails();
    }

    void SetDetails()
    {
        clientNameText.text = clientData.clientName;
        budgetText.text = "$ " + clientData.budget.ToString();
        roomsText.text = clientData.minRooms.ToString();
        if (!clientData.needsGarage)
        {
            carImage.color = Color.black;
        }
        if (!clientData.preferCloseToTransport)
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
        if (!clientData.preferCloseToTransport)
        {
            busImage.color = Color.black;
        }
        if (!clientData.preferCloseToSchool)
        {
            schoolImage.color = Color.black;
        }
    }
}
