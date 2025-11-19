using UnityEngine;

public class ConfirmationPanelManager : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMPro.TextMeshProUGUI messageText;
    HouseData houseData;
    ClientData clientData;

    public void ShowPanel(GameObject house)
    {
        houseData = house.GetComponent<HouseManager>().houseData;

        // messageText.text = message;
        panel.SetActive(true);
    }

    public void HidePanel()
    {
        panel.SetActive(false);
    }   
}
