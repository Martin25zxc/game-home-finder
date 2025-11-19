using JetBrains.Annotations;
using UnityEngine;

[CreateAssetMenu(fileName = "HouseData", menuName = "Scriptable Objects/HouseData")]
public class HouseData : ScriptableObject
{
    [Header("House data")]
    public int rooms;
    public int price;
    public bool hasGarage;
    public bool hasGarden;
    public bool allowsPets;
    public bool closeToTransport;
    public bool closeToSchool;
    

}
