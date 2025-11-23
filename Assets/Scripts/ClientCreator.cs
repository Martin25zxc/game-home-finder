using System.IO;
using UnityEngine;


public class ClientCreator : MonoBehaviour
{
    string dataJson;
    ClientsInfo clientInfo;
    AnalyseHouse analyseHouse;
    SetPanelClient setPanelClient;
    [SerializeField] GameObject clientCardPrefab;
    [SerializeField] Transform panelClients;
    float period;
    float timeAcumulated = 33333f;
    void Start()
    {
        dataJson = Resources.Load<TextAsset>("dataClients").text;
        Debug.Log("Ruta del archivo JSON: " + dataJson);
        clientInfo = JsonUtility.FromJson<ClientsInfo>(dataJson);
    }

    void CreateClient()
    {
        int clientNameIndex = Random.Range(0, clientInfo.names.Length);
        int clientLastnameIndex = Random.Range(0, clientInfo.lastnames.Length);
        int requirementsIndex = Random.Range(0, clientInfo.requirements.Length);
        string clientName = clientInfo.names[clientNameIndex];
        string clientLastname = clientInfo.lastnames[clientLastnameIndex];
        RequirementsClient requirements = clientInfo.requirements[requirementsIndex];
        GameObject clientCard = Instantiate(clientCardPrefab, panelClients);
        ClientData scriptableClient = ScriptableObject.CreateInstance<ClientData>();
        scriptableClient.clientName = clientName + ", " + clientLastname;
        scriptableClient.budget = requirements.budget;
        scriptableClient.minRooms = requirements.minRooms;
        scriptableClient.needsGarage = requirements.needsGarage;
        scriptableClient.hasPets = requirements.hasPets;
        scriptableClient.wantsGarden = requirements.wantsGarden;
        scriptableClient.preferCloseToSchool = requirements.preferCloseToSchool;
        scriptableClient.preferCloseToTransport = requirements.preferCloseToTransport;
        analyseHouse = clientCard.GetComponent<AnalyseHouse>();
        setPanelClient = clientCard.GetComponent<SetPanelClient>();
        analyseHouse.SetClientData(scriptableClient);
        setPanelClient.SetClientData(scriptableClient);
    }

    void Update()
    {
        var prestige = StatsManager.Instance.GetPercent01(StatType.Prestige);
        period = 15 - prestige * 10; // Reduce el periodo a medida que aumenta el prestigio(periodo maximo 15s, minimo 5s)
        timeAcumulated += Time.deltaTime;

        if (timeAcumulated >= period)
        {
            timeAcumulated = 0;
            CreateClient();
        }
    }
}
