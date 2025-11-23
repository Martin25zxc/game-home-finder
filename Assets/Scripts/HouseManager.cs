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
    private bool firstTime = true;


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

    UIFlyToTarget addMoney;
    UIFlyToTarget addtime;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();

        addMoney = GameObject.FindGameObjectWithTag("MoneyFlyer").GetComponent<UIFlyToTarget>();
        addtime = GameObject.FindGameObjectWithTag("TimeFlyer").GetComponent<UIFlyToTarget>();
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
            HideSprite();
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
        if (firstTime && !startingHouse)
        {
            firstTime = false;
            StartCoroutine(FadeInSprite(2f));
        }
        SFXManager.Instance.PlaySFX("doorbell");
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

    public void AddMoneyAnimation()
    {
        if (addMoney != null)
        {
            addMoney.FlyFromWorld(transform.position);
        }       
    }

    public void AddTimeAnimation()
    {
        if (addtime != null)
        {
            addtime.FlyFromWorld(transform.position);
        }
    }
   
   // Hace invisible instantáneamente
    public void HideSprite()
    {
        if (sr == null) return;

        Color c = sr.color;
        c.a = 0f;
        sr.color = c;
    }

    // Fade-in en t segundos
    public IEnumerator FadeInSprite(float duration)
    {
        if (sr == null) yield break;

        float t = 0f;
        Color c = sr.color;
        float startAlpha = c.a;

        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, 1f, t / duration);
            sr.color = c;
            yield return null;
        }

        c.a = 1f;
        sr.color = c;
    }
}
