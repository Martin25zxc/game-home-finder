using UnityEngine;

public class AnalyseHouse : MonoBehaviour
{
    [SerializeField] ClientData clientData;
    float matchValue;

    public void SetClientData(ClientData value) { clientData = value; }
    public float onClientMoved(Collider2D houseCollider)
    {
        HouseManager houseManager = houseCollider.GetComponent<HouseManager>();
        HouseData houseData = houseManager.houseData;

        if (houseData == null) {Debug.Log("No house data found for " + houseCollider.name); return 0f;}
        if (houseData != null)
            matchValue = AnalizerMatch.GetValueMatch(clientData, houseData);
        Debug.Log("Match value for " + clientData.clientName + " and house " + houseCollider.name + " is: " + matchValue);
        return matchValue;
        // comparePreferences(clientData, houseData);
    }


    void comparePreferences(ClientData client, HouseData house)
    {
        //Comparar las preferencias del cliente con las caracteristicas de la casa

        if (client.budget >= house.price)
        {
            Debug.Log("La casa esta dentro del presupuesto del cliente.");
        }
        else
        {
            Debug.Log("La casa excede el presupuesto del cliente.");
        }
    }
}
