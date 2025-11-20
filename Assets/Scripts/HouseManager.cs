using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HouseManager : MonoBehaviour
{
    private bool isOccupied;
    [Header("Casa inicial")]
    [SerializeField] public bool startingHouse = false;

    [SerializeField] public HouseData houseData;


    public bool IsOccupied => isOccupied;
    [SerializeField] GameObject vacancyIcon;
    [SerializeField] Canvas houseCanvas;
    [Header("Materials")]
    [SerializeField] Material activeMaterial;
    private Material inactiveMaterial;


    [Tooltip("Grid elements to display house data")]
    [SerializeField] TextMeshProUGUI priceDisplay;
    [SerializeField] TextMeshProUGUI roomDisplay;
    [SerializeField] Image garageIcon;
    [SerializeField] Image petIcon;
    [SerializeField] Image gardenIcon;
    [SerializeField] Image schoolIcon;
    [SerializeField] Image transportIcon;


    [Header("Respawn")]
    [SerializeField] private float respawnTime = 12f;

    private Collider2D col;
    private SpriteRenderer sr;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        if (houseData != null) SetDataDisplay();
        //Guarda el material original
        inactiveMaterial = sr.sharedMaterial;

        if (startingHouse)
        {
            VacateHouse();
        }
        else
        {
            OccupyHouse();
        }
    }

    void OnMouseEnter()
    {
        if (!isOccupied)
            CursorManager.Instance.SetHouseHover();
    }
    void OnMouseExit()
    {
        CursorManager.Instance.SetHouseExit();
    }

    public void OccupyHouse()
    {
        isOccupied = true;
        if (vacancyIcon != null) vacancyIcon.SetActive(false);
        /*
        // Desactivar interaccion visual
        if (col != null) col.enabled = false;
        if (sr != null) sr.color = new Color(1, 1, 1, 0.35f);
        */
        sr.material = inactiveMaterial;

        if (houseCanvas != null) houseCanvas.enabled = false;

        //StartCoroutine(ReviveRoutine());
    }

    public void VacateHouse()
    {
        isOccupied = false;
        if (vacancyIcon != null) vacancyIcon.SetActive(true);
         if (houseCanvas != null) houseCanvas.enabled = false;


        // Aplica el material de casa vacia
        sr.material = activeMaterial;
    }

    private IEnumerator ReviveRoutine()
    {
        yield return new WaitForSeconds(respawnTime);

        //AssignEasyHouseData();
        VacateHouse();
        SetDataDisplay();
    }

    private void SetDataDisplay()
    {
        if (houseData == null) return;
        if (priceDisplay != null) priceDisplay.text = "$" + houseData.price.ToString();
        if (roomDisplay != null) roomDisplay.text = houseData.rooms.ToString();
        if (garageIcon != null) garageIcon.color = GetStatusColor(houseData.hasGarage);
        if (gardenIcon != null) gardenIcon.color = GetStatusColor(houseData.hasGarden);
        if (petIcon != null) petIcon.color = GetStatusColor(houseData.allowsPets);
        if (schoolIcon != null) schoolIcon.color = GetStatusColor(houseData.closeToSchool);
        if (transportIcon != null) transportIcon.color = GetStatusColor(houseData.closeToTransport);

    }

    public void ShowInfo()
    {
        if (houseCanvas != null && !isOccupied) houseCanvas.enabled = !houseCanvas.enabled;
    }

    private Color GetStatusColor(bool status)
    {
        return status ? Color.white : Color.black;
    }

    public void ReactToScore(float score)
    {
        //Aqui se pueden agregar reacciones visuales segun el score obtenido
        Debug.Log("House " + gameObject.name + " received a score of: " + score);
    }
    /*
        private void AssignEasyHouseData()
        {
            var clone = ScriptableObject.CreateInstance<HouseData>();
            float rand = Random.Range(0.7f, 1.2f);
            clone.price = Mathf.RoundToInt(houseData.price * rand);
            int roomsModifier = Random.Range(0, 3);

            clone.rooms = Mathf.Max(1, houseData.rooms + (roomsModifier == 0 ? -1 : (roomsModifier == 1 ? 1 : 0)));
            clone.hasGarage = houseData.hasGarage;
            clone.hasGarden = houseData.hasGarden;
            clone.allowsPets = houseData.allowsPets;
            clone.distanceToTransportation = Mathf.Min(houseData.distanceToTransportation, 8);
            houseData = clone;

            DialogueManager.Instance.ShowRandomFromGroup(DialogueGroup.RespawnVivienda);
        }*/
}
