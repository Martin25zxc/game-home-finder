using UnityEngine;
using TMPro;

public enum PropertyType { House, Apartment, SharedFlat }

public class ClientCardUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text infoText;

    [Header("Display")]
    public string displayName = "Cliente";

    [Header("Restricciones duras")]
    public int maxBudget = 150000;
    public bool requiresPMR = false;
    public bool hasPet = false;

    [Header("Preferencias (soft)")]
    public int minRooms = 2;
    public bool wantGarden = false;
    public bool wantGarage = false;
    public bool wantNearTransport = true;

    [Header("Tipo preferido (opcional)")]
    public bool preferredTypeEnabled = false;
    public PropertyType preferredType = PropertyType.Apartment;

    [Header("Fuente de datos (opcional)")]
    public ClientData scriptable;

    private void Awake() { RefreshText(); }
    private void OnValidate() { RefreshText(); }

    [ContextMenu("Apply From Scriptable")]
    public void ApplyFromScriptable()
    {
        if (scriptable == null) return;

        if (!string.IsNullOrEmpty(scriptable.clientName))
            displayName = scriptable.clientName;

        maxBudget = Mathf.RoundToInt(scriptable.budget);
        hasPet = scriptable.hasPets;
        minRooms = Mathf.Max(1, scriptable.familyMembers >= 3 ? 3 : 2);

        wantGarage = scriptable.needsGarage;
        wantNearTransport = ContainsIgnoreCase(scriptable.nearbyPreferences, "transporte");
        wantGarden = ContainsIgnoreCase(scriptable.extraPreferences, "jardin");

        preferredTypeEnabled = false;

        RefreshText();
    }

    private void RefreshText()
    {
        if (!infoText) return;
        infoText.text = $"{displayName} — {minRooms} ambientes\n" +
                        $"${maxBudget:n0}" +
                        (hasPet ? " Mascota" : "");
    }

    private static bool ContainsIgnoreCase(string[] arr, string token)
    {
        if (arr == null || arr.Length == 0 || string.IsNullOrEmpty(token)) return false;
        token = token.ToLowerInvariant();
        foreach (var s in arr) if (!string.IsNullOrEmpty(s) && s.ToLowerInvariant().Contains(token)) return true;
        return false;
    }
}
