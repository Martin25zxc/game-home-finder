using System;

[Serializable]
public class ClientsInfo
{
    public RequirementsClient[] requirements;
    public string[] names;
    public string[] lastnames;
}

[Serializable]
public class RequirementsClient
{
    public float budget;
    public int minRooms;
    public bool needsGarage;
    public bool hasPets;
    public bool wantsGarden;
    public bool preferCloseToSchool;
    public bool preferCloseToTransport;
}
