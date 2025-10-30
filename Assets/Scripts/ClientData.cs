using UnityEngine;

[CreateAssetMenu(fileName = "ClientData", menuName = "Scriptable Objects/ClientData")]
public class ClientData : ScriptableObject
{
    [Header("Client data")]
    public string clientName;
    public int familyMembers;
    public float budget;
    public bool hasPets;
    public bool hasKids;
    public bool needsGarage;
    public int minRooms;
    public bool wantsGarden;
    public float? distanceToTransportation;

    [Header("Preferences")]
    public string[] nearbyPreferences;
    public string[] extraPreferences;

    
}   
