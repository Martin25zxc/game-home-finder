using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class AnalizerMatch
{
    // Reduce el valor del match por cada rooms que sobrepasa las requeridas por el cliente
    static float coefficientForExtraRooms = 0.1f;
    // Reduce el valor del match si la casa tiene garage y el cliente no lo requiere (opcional)
    static float coefficientForGarage = 0.1f;
    // Reduce el valor del match si la casa permite mascotas y el cliente no tiene mascotas (opcional)
    static float coefficientForPets = 0.1f;
    // Reduce el valor del match cuando el jardín no coincide con lo que quiere el cliente (opcional)
    static float coefficientForGarden = 0.2f;

    // Devuelve un valor entre 0 y 1 que indica qué tan bien se ajusta la casa a las preferencias del cliente.
    // Si alguna condición OBLIGATORIA no se cumple, devuelve 0.
    public static float GetValueMatch(ClientData client, HouseData house)
    {
        float[] valuesMatch = GetValuesMatch(client, house).Values.ToArray();
        float totalMatch = 1f;
        foreach (float value in valuesMatch)
        {
            totalMatch *= value;
        }
        // aseguramos que quede entre 0 y 1
        return Mathf.Clamp01(totalMatch);
    }

    public static Dictionary<string, float> GetValuesMatch(ClientData client, HouseData house)
    {
        Dictionary<string, float> matchValues = new Dictionary<string, float>();

        matchValues["budget"] = IsWithinBudget(client, house);          // OBLIGATORIO
        matchValues["rooms"] = HasEnoughRooms(client, house);           // OBLIGATORIO (+ penalización por exceso)
        matchValues["pets"] = CheckPets(client, house);                 // OBLIGATORIO si tiene mascotas, opcional si no
        matchValues["garage"] = CheckGarage(client, house);             // OBLIGATORIO si necesita garage, opcional si no
        matchValues["garden"] = CheckGarden(client, house);             // SIEMPRE OPCIONAL
        matchValues["bus"] = CheckDistanceTransportation(client, house);// OPCIONAL (por ahora sin penalizar fuerte)

        return matchValues;
    }

    // --- CONDICIONES OBLIGATORIAS ---

    // Presupuesto: si no alcanza, match = 0
    private static float IsWithinBudget(ClientData client, HouseData house)
    {
        return client.budget >= house.price ? 1f : 0f;
    }

    // Habitaciones: debe tener al menos las requeridas. Las extra penalizan un poco pero no matan el match.
    private static float HasEnoughRooms(ClientData client, HouseData house)
    {
        if (house.rooms < client.minRooms)
            return 0f; // obligatorio

        int extraRooms = house.rooms - client.minRooms;
        if (extraRooms <= 0)
            return 1f;

        float value = 1f - extraRooms * coefficientForExtraRooms;
        // que nunca baje de 0.5 solo por tener demasiadas habitaciones
        return Mathf.Clamp(value, 0.5f, 1f);
    }

    // --- OPCIONALES / CONDICIONALES ---

    // Mascotas: si el cliente tiene, la casa DEBE permitir. Si no tiene, casa apta mascotas solo penaliza un poco.
    private static float CheckPets(ClientData client, HouseData house)
    {
        if (client.hasPets)
        {
            // obligatorio
            return house.allowsPets ? 1f : 0f;
        }

        // opcional: si el cliente no tiene mascotas, una casa "pet friendly" baja un poco el match
        return house.allowsPets ? 1f - coefficientForPets : 1f;
    }

    // Garage: si el cliente necesita, la casa DEBE tener. Si no, solo penaliza un poco si la casa tiene garage.
    private static float CheckGarage(ClientData client, HouseData house)
    {
        if (client.needsGarage)
        {
            // obligatorio
            return house.hasGarage ? 1f : 0f;
        }

        // opcional
        return house.hasGarage ? 1f - coefficientForGarage : 1f;
    }

    // Jardín: nunca es obligatorio. Mismatch solo baja el match.
    private static float CheckGarden(ClientData client, HouseData house)
    {
        // si el cliente quiere jardin y la casa no tiene => penaliza
        // si el cliente NO quiere jardin y la casa sí tiene => también penaliza un poco
        if (client.wantsGarden && !house.hasGarden)
            return 1f - coefficientForGarden;

        if (!client.wantsGarden && house.hasGarden)
            return 1f - coefficientForGarden;

        // coincide (ambos quieren o ambos no) → perfecto
        return 1f;
    }

    // Transporte: por ahora lo dejamos opcional sin matar el match.
    // Cuando definas bien el tipo, podés meter una penalización suave aquí.
    private static float CheckDistanceTransportation(ClientData client, HouseData house)
    {
        if (client.distanceToTransportation != null)
        {
            // Ejemplo futuro (cuando tengas claro el tipo):
            // si la casa está más lejos de lo que le gustaría, podés bajar un poco el valor
            // sin llegar a 0.
            // return house.distanceToTransportation <= client.distanceToTransportation ? 1f : 0.8f;
        }

        // sin preferencia → no afecta
        return 1f;
    }
}
