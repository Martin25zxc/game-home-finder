using UnityEngine;

[CreateAssetMenu(fileName = "HouseData", menuName = "Scriptable Objects/HouseData")]
public class HouseData : ScriptableObject
{
    [Header("House data")]
    public int rooms;
    public int price;
    public bool hasGarage;
    public bool allowsPets;
    public string[] nearbyLocations;
    public string[] specialFeatures;
}
