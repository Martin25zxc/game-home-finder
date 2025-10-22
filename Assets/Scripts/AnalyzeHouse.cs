using UnityEngine;

public class AnalyseHouse : MonoBehaviour
{
    [SerializeField ]ClientData clientData;

    
    public void onClientMoved(Collider2D houseCollider)
    {
        HouseStatus houseStatus = houseCollider.GetComponent<HouseStatus>();
        HouseData houseData = houseStatus.houseData;
        if (houseData != null)
        {
            comparePreferences(clientData, houseData);
        }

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
