using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class AnalizerMatch
{
    // Reduce el valor del match por cada rooms que sobrepasa las requeridas por el cliente
    static float coefficientForExtraRooms = 0.1f;
    // Reduce el valor del match si la casa tiene garage y el cliente no lo requiere
    static float coefficientForGarage = 0.1f;
    // Reduce el valor del match si la casa permite mascotas y el cliente no tiene mascotas
    static float coefficientForPets = 0.1f;
    // Reduce el valor del match si la casa tiene jardín y el cliente no lo quiere
    static float coefficientForGarden = 0.1f;
    // public static Dictionary<string, float> matchValues;

    // Devuelve un valor entre 0 y 1 que indica que tan bien se ajusta la casa a las preferencias del cliente, si es 0 no cumple alguna preferencia obligatoria
    public static float GetValueMatch(ClientData client, HouseData house)
    {
        float[] valuesMatch = GetValuesMatch(client, house).Values.ToArray();
        float totalMatch = 1f;
        foreach (float value in valuesMatch)
        {
            totalMatch *= value;
        }
        return totalMatch;
    }

    public static Dictionary<string, float> GetValuesMatch(ClientData client, HouseData house)
    {
        Dictionary<string, float> matchValues = new Dictionary<string, float>();

        matchValues["budget"] = IsWithinBudget(client, house);
        matchValues["rooms"] = HasEnoughRooms(client, house);
        matchValues["pets"] = CheckPets(client, house);
        matchValues["garage"] = CheckGarage(client, house);
        matchValues["garden"] = CheckGarden(client, house);
        matchValues["bus"] = CheckDistanceTransportation(client, house);

        return matchValues;
    }

    // Verifica si la casa esta dentro del presupuesto del cliente
    private static float IsWithinBudget(ClientData client, HouseData house)
    {
        return client.budget >= house.price ? 1 : 0;
    }

    // Verifica si la casa tiene al menos la cantidad de habitaciones requeridas por el cliente y penaliza por habitaciones extra
    private static float HasEnoughRooms(ClientData client, HouseData house)
    {
        if (house.rooms >= client.minRooms)
        {
            return 1 - (house.rooms - client.minRooms) * coefficientForExtraRooms;
        }
        return 0;
    }

    // Si el cliente necesita garage, la casa debe tenerlo. Si no lo necesita, penaliza si la casa lo tiene
    private static float CheckGarage(ClientData client, HouseData house)
    {
        if (client.needsGarage)
        {
            return house.hasGarage ? 1 : 0;
        }
        return house.hasGarage ? 1 - coefficientForGarage : 1;
    }

    // Si el cliente tiene mascotas, la casa debe permitirlas. Si no tiene mascotas, penaliza si la casa las permite
    private static float CheckPets(ClientData client, HouseData house)
    {
        if (client.hasPets)
        {
            return house.allowsPets ? 1 : 0;
        }
        return house.allowsPets ? 1 - coefficientForPets : 1;
    }

    // Si el cliente quiere jardín, la casa debe tenerlo. Si no lo quiere, penaliza si la casa lo tiene
    private static float CheckGarden(ClientData client, HouseData house)
    {
        if (client.wantsGarden)
        {
            return house.hasGarden ? 1 : 0;
        }
        return house.hasGarden ? 1 - coefficientForGarden : 1;
    }
    
    // Verifica si la distancia a transporte cumple con la preferencia del cliente
    private static float CheckDistanceTransportation(ClientData client, HouseData house)
    {
        if (client.distanceToTransportation != null)
        {
            //Descomentar al pasar a bool
            //return house.distanceToTransportation <= client.distanceToTransportation ? 1 : 0;
        }
        return 1;
    }
}