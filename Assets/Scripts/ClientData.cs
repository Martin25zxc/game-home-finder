using UnityEngine;

[CreateAssetMenu(fileName = "ClientData", menuName = "Scriptable Objects/ClientData")]
public class ClientData : ScriptableObject
{
    [Header("Client data")]
    public string clientName;
    public float budget;
    public bool hasPets;
    public bool needsGarage;
    public int minRooms;
    public bool wantsGarden;
    public bool preferCloseToSchool;
    public bool preferCloseToTransport;

    [Header("Preferences")]
    public string[] nearbyPreferences;
    public string[] extraPreferences;
}
