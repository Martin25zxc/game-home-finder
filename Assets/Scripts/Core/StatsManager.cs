using UnityEngine;
using System.Collections.Generic;

public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance { get; private set; }

    [System.Serializable]
    public struct StatEntry
    {
        public StatType type; // Enum del stat
        public StatChannel channel; // datos y eventos de ese stat
    }

    [Header("Stats configurables")]
    public List<StatEntry> statsList = new List<StatEntry>();

    // Diccionario para acceso rápido por código
    private Dictionary<StatType, StatChannel> statsDictionary;

    private void Awake()
    {
        Debug.Log("Creandooo.");
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        statsDictionary = new Dictionary<StatType, StatChannel>();
        foreach (var entry in statsList)
        {
            if (!statsDictionary.ContainsKey(entry.type))
            {
                statsDictionary.Add(entry.type, entry.channel);
            }
            else
            {
                Debug.LogWarning($"[StatsManager] Tipo duplicado en lista: {entry.type}");
            }
        }

        foreach (var stat in statsDictionary)
            stat.Value.Initialize();
    }

    // ================== Manejo por % (creo que seria la ideal) ==================

    public void SetPercent(StatType type, float percent01)
    {
        var channel = Get(type);
        channel?.SetPercent(percent01);
    }

    public void AddPercent(StatType type, float percent01)
    {
        var channel = Get(type);
        channel?.AddPercent(percent01);
    }

    public void RemovePercent(StatType type, float percent01)
    {
        var channel = Get(type);
        channel?.RemovePercent(percent01);
    }

    public float GetPercent01(StatType type)
    {
        var channel = Get(type);
        return channel?.Current01() ?? 0f;
    }

    // ================== Manejo de puntos concretos(valores absolutos) ===================

    public void SetPoints(StatType type, int points)
    {
        var channel = Get(type);
        channel?.SetPoints(points);
    }

    public void AddPoints(StatType type, int points)
    {
        var channel = Get(type);
        channel?.AddPoints(points);
    }

    public void RemovePoints(StatType type, int points)
    {
        var channel = Get(type);
        channel?.RemovePoints(points);
    }

    // ==================Transacciones===================

    /// <summary>
    /// Venta de vivienda: aplicá cambios a varios stats de una.
    /// Ej: prestigeDelta01=+0.08f, bossDelta01=+0.05f
    /// </summary>
    public void ApplySaleOutcome(float prestigeDelta01, float bossDelta01, float financialHealthDelta01)
    {
        ApplyDelta01(StatType.Prestige, prestigeDelta01);
        ApplyDelta01(StatType.BossApproval, bossDelta01);
        ApplyDelta01(StatType.FinancialHealth, financialHealthDelta01);
    }

    /// <summary>
    /// item que afecta a un solo stat (marketing/catering/etc.).
    /// </summary>
    public void ApplyItemTo(StatType target, float delta01)
    {
        ApplyDelta01(target, delta01);
    }

    /// <summary>
    /// Penalizacion por inactividad/tiempo.
    /// Ej: cada 10s → Penalize(Prestige, -0.02f)
    /// </summary>
    public void Penalize(StatType target, float negativeDelta01)
    {
        ApplyDelta01(target, negativeDelta01); // si es negativo, resta!
    }

    private void ApplyDelta01(StatType type, float delta01)
    {
        if (delta01 > 0f) AddPercent(type, delta01);
        else RemovePercent(type, -delta01);
    }

    private StatChannel Get(StatType type)
    {
        if (statsDictionary == null)
        {
            Debug.LogError("[StatsManager] Diccionario no inicializado.");
            return null;
        }
        if (statsDictionary.TryGetValue(type, out var channel)) return channel;

        Debug.LogWarning($"[StatsManager] Stat '{type}' no encontrado en statsList.");
        return null;
    }
    public StatChannel GetChannel(StatType type)
    {
        return Get(type);
    }

    public void RefreshAll()
    {
        foreach (var stat in statsDictionary)
            stat.Value.SetPoints(stat.Value.current);
    }
}
