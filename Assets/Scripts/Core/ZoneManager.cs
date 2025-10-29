using System;
using System.Collections.Generic;
using UnityEngine;

public class ZoneManager : MonoBehaviour
{
    [SerializeField] private string zoneName;
    public string ZoneName => zoneName;

    [SerializeField] float maxReactivationCooldown = 300f;
    float reactivationCooldown;
    private int totalHousesInZone;
    private List<HouseManager> housesInZone;





    void Start()
    {
        totalHousesInZone = getHousesInZone().Count;
        Debug.Log(getHousesInZone().Count + " houses found in zone: " + zoneName);
        housesInZone = getHousesInZone();
        reactivationCooldown = maxReactivationCooldown;
    }

    void Update()
    {
        // Cada cierto tiempo, reactivar una casa ocupada
        if (reactivationCooldown > 0f)
        {
            reactivationCooldown -= Time.deltaTime;
            if (reactivationCooldown <= 0f)
            {
                FreeOccupiedHouse();
                reactivationCooldown = maxReactivationCooldown;

            }

        }
    }
    public List<HouseManager> getHousesInZone()
    {
        // Lógica para obtener las casas en esta zona
        List<HouseManager> houses = new List<HouseManager>();
        foreach (Transform child in transform)
        {
            HouseManager houseManager = child.GetComponent<HouseManager>();
            if (houseManager != null)
            {
                houses.Add(houseManager);
            }
        }
        return houses;

    }
    // Reactiva una casa ocupada al azar
    void FreeOccupiedHouse()
    {
        List<HouseManager> unoccupiedHouses = GetUnoccupiedHouses();
        if (unoccupiedHouses.Count <= 0) return;

        int randomIndex = UnityEngine.Random.Range(0, unoccupiedHouses.Count);
        HouseManager houseToReactivate = unoccupiedHouses[randomIndex];
        houseToReactivate.VacateHouse();

    }
    // Obtiene la lista de casas no ocupadas en la zona
    List<HouseManager> GetUnoccupiedHouses()
    {
        List<HouseManager> unoccupiedHouses = new List<HouseManager>();
        foreach (HouseManager house in housesInZone)
        {
            if (!house.IsOccupied)
            {
                unoccupiedHouses.Add(house);
            }
        }
        return unoccupiedHouses;
    }

}
