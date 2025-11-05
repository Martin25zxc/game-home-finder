using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HouseManager : MonoBehaviour
{
    private bool isOccupied;
    [SerializeField] public HouseData houseData;


    public bool IsOccupied => isOccupied;
    [SerializeField] GameObject vacancyIcon;
    [SerializeField] Canvas houseCanvas;

    [Tooltip("Grid elements to display house data")]
    [SerializeField] TextMeshProUGUI priceDisplay;
    [SerializeField] TextMeshProUGUI roomDisplay;
    [SerializeField] Image garageIcon;
    [SerializeField] Image petIcon;
    [SerializeField] Image gardenIcon;
    [SerializeField] Image specialIcon;


    void Start()
    {
        if (houseData != null)
        {
            SetDataDisplay();
        }
        isOccupied = false;
        vacancyIcon.SetActive(true);
        houseCanvas.enabled = false;
    }

    void OnMouseEnter()
    {
        if (!isOccupied)
        {
            CursorManager.Instance.SetHouseHover();
        }
    }

    void OnMouseExit()
    {
        CursorManager.Instance.SetHouseExit();
    }

    public void OccupyHouse()
    {
        isOccupied = true;
        vacancyIcon.SetActive(false);
    }

    public void VacateHouse()
    {
        isOccupied = false;
        vacancyIcon.SetActive(true);
    }

    void SetDataDisplay()
    {
        priceDisplay.text = "$" + houseData.price.ToString();
        roomDisplay.text = houseData.rooms.ToString();
        garageIcon.color = GetStatusColor(houseData.hasGarage);
        gardenIcon.color = GetStatusColor(houseData.hasGarden);
        petIcon.color = GetStatusColor(houseData.allowsPets);
    }

    public void ShowInfo()
    {
        houseCanvas.enabled = !houseCanvas.enabled;
    }

    Color GetStatusColor(bool status)
    {
        return status ? Color.white : Color.black;
    }
    public void ReactToScore(float score)
    {
        //Aqui se pueden agregar reacciones visuales segun el score obtenido
        Debug.Log("House " + gameObject.name + " received a score of: " + score);
    }
}
