using System.Collections.Generic;
using UnityEngine;

public class CityManager : MonoBehaviour
{
    [Tooltip("Lista de zonas de la ciudad.")]
    [SerializeField] private List<ZoneManager> zones;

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
