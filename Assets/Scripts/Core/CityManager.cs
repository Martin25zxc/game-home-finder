using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CityManager : MonoBehaviour
{
    [Tooltip("Lista de zonas de la ciudad.")]
    [SerializeField] private List<ZoneManager> zones;

    // Cooldown para llamar una zona
    float zoneReactivationCooldown;

    //Cooldown para llamar una zona a que reactive una casa
    [Tooltip("Tiempo maximo para que una zona reactive una casa.")]
    [SerializeField] float maxZoneReactivationCooldown = 10f;
   

    List<ZoneManager> activeZones;


    void Awake()
    {
        zones = new List<ZoneManager>(GetComponentsInChildren<ZoneManager>(true));
    }


    void Start()
    {
        activeZones = GetActiveZones();
        
        zoneReactivationCooldown = maxZoneReactivationCooldown;

    }
    void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            //  Si el clic está sobre la UI, cancelamos
            if (EventSystem.current.IsPointerOverGameObject()
                || EventSystem.current.currentSelectedGameObject != null)
                return;

            //  Si no hay UI debajo, seguimos con el raycast
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.Raycast(mousePos, Vector2.zero);


            if (hit.collider != null)
            {

                var house = hit.collider.GetComponent<HouseManager>();
                if (house != null)
                    house.ShowInfo();
            }
        }

        // Cada cierto tiempo, activar la reactivacion de una casa en una zona
        if (zoneReactivationCooldown > 0f)
        {
            zoneReactivationCooldown -= Time.deltaTime;
            if (zoneReactivationCooldown <= 0f)
            {
                ActivateHouseReactivationInZones();
                zoneReactivationCooldown = maxZoneReactivationCooldown;
            }
        }
    }


    // obtiene una zona por su nombre
    public ZoneManager GetZoneByName(string zoneName)
    {
        return zones.Find(z => z.ZoneName == zoneName);
    }

    //obtiene todas las zonas activas
    public List<ZoneManager> GetActiveZones()
    {
        return zones.FindAll(z => z.gameObject.activeInHierarchy);
    }

    //cambia el estado activo de una zona segun su nombre
    public void SetZoneActive(string zoneName, bool active)
    {
        ZoneManager zone = GetZoneByName(zoneName);
        if (zone != null)
        {
            zone.gameObject.SetActive(active);
        }
    }
    private void UpdateActiveZones()
    {
        activeZones = zones.FindAll(z => z.gameObject.activeInHierarchy);
    }


    private void ActivateHouseReactivationInZones()
    {
        UpdateActiveZones();

        if (activeZones.Count == 0)
        {
            Debug.LogWarning("No active zones available.");
            return;
        }

        int randomIndex = Random.Range(0, activeZones.Count);
        activeZones[randomIndex].TriggerHouseReactivation();
    }

}
