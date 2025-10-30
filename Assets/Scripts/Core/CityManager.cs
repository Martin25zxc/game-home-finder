using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CityManager : MonoBehaviour
{
    [Tooltip("Lista de zonas de la ciudad.")]
    [SerializeField] private List<ZoneManager> zones;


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
    }


    // obtiene una zona por su nombre
    public ZoneManager GetZoneByName(string zoneName)
    {
        return zones.Find(z => z.ZoneName == zoneName);
    }

    //obtiene todas las zonas activas
    public List<ZoneManager> GetActiveZones()
    {
        return zones.FindAll(z => z.gameObject.activeSelf);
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

}
