using TMPro;
using UnityEngine;

public class HouseManager : MonoBehaviour
{
    private bool isOccupied;
    [SerializeField] public HouseData houseData;


    public bool IsOccupied => isOccupied;
    [SerializeField] GameObject vacancyIcon;
    [SerializeField] Canvas houseCanvas;
    [SerializeField] TextMeshProUGUI dataDisplay;

    void Start()
    {
        if (houseData != null && dataDisplay != null)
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
            CursorManager.Instance.SetInteractWithHouse();
        }
    }

    void OnMouseExit()
    {
        CursorManager.Instance.SetDefault();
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
        dataDisplay.text = houseData.GetHouseInfo("ES");
    }

    public void ShowInfo()
    {
        houseCanvas.enabled = !houseCanvas.enabled;
    }

    public void ReactToScore (float score){
        //Aqui se pueden agregar reacciones visuales segun el score obtenido
        Debug.Log("House " + gameObject.name + " received a score of: " + score);
    }
}
