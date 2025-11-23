using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class AnalizerMatch
{
    // BONUS por "extra" 
    static readonly float bonusExtra = 0.02f;

    // Penalizacion suave cuando una preferencia opcional
    static readonly float penaltyOptional = 0.1f;

    // Devuelve un valor entre 0 y 1 que indica qué tan bien se ajusta la casa a las preferencias del cliente.
    // Si alguna condicion OBLIGATORIA no se cumple, devuelve 0.
    public static float GetValueMatch(ClientData client, HouseData house)
    {
        float[] valuesMatch = GetValuesMatch(client, house).Values.ToArray();
        float totalMatch = 1f;

        foreach (float value in valuesMatch)
        {
            totalMatch *= value;
        }

        return Mathf.Clamp01(totalMatch);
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
        matchValues["school"] = CheckSchool(client, house);

        return matchValues;
    }

    // ---------------------------------------------------------------------
    // OBLIGATORIOS
    // - Si tiene menos que el mínimo = 0 (obligatorio)
    // - Si tiene igual = 1.
    // - Si tiene más = 1 + bonusExtra
    // ---------------------------------------------------------------------

    // Presupuesto: si no alcanza, match = 0. Si alcanza, 1.
    private static float IsWithinBudget(ClientData client, HouseData house)
    {
        return client.budget >= house.price ? 1f : 0f;
    }

    private static float HasEnoughRooms(ClientData client, HouseData house)
    {
        if (house.rooms < client.minRooms)
            return 0f;

        if (house.rooms == client.minRooms)
            return 1f;


        return 1f + bonusExtra;
    }
    private static float CheckPets(ClientData client, HouseData house)
    {
        if (client.hasPets)
        {
            return house.allowsPets ? 1f : 0f;
        }

        return house.allowsPets ? 1f + bonusExtra : 1f;
    }

    private static float CheckGarage(ClientData client, HouseData house)
    {
        if (client.needsGarage)
        {
            // obligatorio
            return house.hasGarage ? 1f : 0f;
        }

        // no lo pidio, pero tener garage es un plus
        return house.hasGarage ? 1f + bonusExtra : 1f;
    }

    // ---------------------------------------------------------------------
    // OPCIONALES (no tiran el match a 0 si no se cumplen)
    // - Si lo quiere y la casa SI tiene = 1.
    // - Si lo quiere y la casa NO tiene = penaliza un poco.
    // - Si no le interesa y la casa tiene = extra positivo.
    // ---------------------------------------------------------------------

    private static float CheckGarden(ClientData client, HouseData house)
    {
        if (client.wantsGarden)
        {
            if (house.hasGarden)
                return 1f;

            return 1f - penaltyOptional;
        }
        return house.hasGarden ? 1f + bonusExtra : 1f;
    }
    private static float CheckDistanceTransportation(ClientData client, HouseData house)
    {
        if (client.preferCloseToTransport)
        {
            if (house.closeToTransport)
                return 1f;

            return 1f - penaltyOptional;
        }
        return house.closeToTransport ? 1f + bonusExtra : 1f;
    }

    // Escuela
    private static float CheckSchool(ClientData client, HouseData house)
    {
        if (client.preferCloseToSchool)
        {
            if (house.closeToSchool)
                return 1f;

            return 1f - penaltyOptional;
        }

        return house.closeToSchool ? 1f + bonusExtra : 1f;
    }
}
