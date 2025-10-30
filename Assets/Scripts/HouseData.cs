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
    public float distanceToTransportation;
    public string[] nearbyLocations;
    public string[] specialFeatures;

    public string GetHouseInfo(string language)
    {
        string info;
        switch (language)
        {
            case "EN":
                info =
                   $"<color=#FFD700><b>Rooms:</b></color> <color=#FFFFFF>{rooms}</color>\n" +
                   $"<color=#FFD700><b>Price:</b></color> <color=#00FF00>${price}</color>\n" +
                   $"<color=#FFD700><b>Garage:</b></color> <color={(hasGarage ? "#00FF00" : "#FF0000")}>{(hasGarage ? "Yes" : "No")}</color>\n" +
                   $"<color=#FFD700><b>Garden:</b></color> <color={(hasGarden ? "#00FF00" : "#FF0000")}>{(hasGarden ? "Yes" : "No")}</color>\n" +
                   $"<color=#FFD700><b>Allows Pets:</b></color> <color={(allowsPets ? "#00FF00" : "#FF0000")}>{(allowsPets ? "Yes" : "No")}</color>\n" +
                   $"<color=#FFD700><b>Distance to Transportation:</b></color> <color=#FFFFFF>{distanceToTransportation} m</color>\n" +
                   $"<color=#FFD700><b>Nearby Locations:</b></color> <color=#FFFFFF>{string.Join(", ", nearbyLocations)}</color>\n" +
                   $"<color=#FFD700><b>Special Features:</b></color> <color=#FFFFFF>{string.Join(", ", specialFeatures)}</color>";
                break;
            case "ES":
                info =
                    $"<color=#FFD700><b>Habitaciones:</b></color> <color=#FFFFFF>{rooms}</color>\n" +
                    $"<color=#FFD700><b>Precio:</b></color> <color=#00FF00>${price}</color>\n" +
                    $"<color=#FFD700><b>Garaje:</b></color> <color={(hasGarage ? "#00FF00" : "#FF0000")}>{(hasGarage ? "Sí" : "No")}</color>\n" +
                    $"<color=#FFD700><b>Jardín:</b></color> <color={(hasGarden ? "#00FF00" : "#FF0000")}>{(hasGarden ? "Sí" : "No")}</color>\n" +
                    $"<color=#FFD700><b>Se permiten mascotas:</b></color> <color={(allowsPets ? "#00FF00" : "#FF0000")}>{(allowsPets ? "Sí" : "No")}</color>\n" +
                    $"<color=#FFD700><b>Distancia al transporte:</b></color> <color=#FFFFFF>{distanceToTransportation} km</color>\n" +
                    $"<color=#FFD700><b>Lugares cercanos:</b></color> <color=#FFFFFF>{string.Join(", ", nearbyLocations)}</color>\n" +
                    $"<color=#FFD700><b>Características especiales:</b></color> <color=#FFFFFF>{string.Join(", ", specialFeatures)}</color>";
                break;
            // Otros idiomas pueden añadirse aquí
            default:
                info = "Language not supported.";
                break;
        }

        return info;
    }
}
