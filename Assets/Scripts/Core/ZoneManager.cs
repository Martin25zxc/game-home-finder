using System;
using System.Collections.Generic;
using UnityEngine;

public class ZoneManager : MonoBehaviour
{
    [SerializeField] private string zoneName;
    public string ZoneName => zoneName;

    private bool reactivateHouse = false;

    private int totalHousesInZone;
    private List<HouseManager> housesInZone;





    void Start()
    {
        totalHousesInZone = getHousesInZone().Count;
        Debug.Log(getHousesInZone().Count + " houses found in zone: " + zoneName);
        housesInZone = getHousesInZone();
        
    }

    void Update()
    {
        // Cada cierto tiempo, reactivar una casa ocupada determinado por el CityManager
        
        if (reactivateHouse)
        {
            FreeOccupiedHouse();
            reactivateHouse = false;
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
        List<HouseManager> occupiedHouses = GetOccupiedHouses();
        if (occupiedHouses.Count <= 0) return;

        int randomIndex = UnityEngine.Random.Range(0, occupiedHouses.Count);
        HouseManager houseToReactivate = occupiedHouses[randomIndex];
        houseToReactivate.VacateHouse();

    }
    // Obtiene la lista de casas no ocupadas en la zona
    List<HouseManager> GetOccupiedHouses()
    {
        List<HouseManager> occupiedHouses = new List<HouseManager>();
        foreach (HouseManager house in housesInZone)
        {
            if (house.IsOccupied)
            {
                occupiedHouses.Add(house);
            }
        }
        return occupiedHouses;
    }

    public void TriggerHouseReactivation()
    {
        reactivateHouse = true;
    }
}
