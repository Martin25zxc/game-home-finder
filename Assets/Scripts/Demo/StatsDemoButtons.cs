using UnityEngine;

public class StatsDemoButtons : MonoBehaviour
{
    [Header("Match Ideal (venta perfecta)")]
    [Range(0f, 1f)] public float idealPrestige = 0.08f;
    [Range(0f, 1f)] public float idealBoss = 0.05f;
    [Range(0f, 1f)] public float idealFinancialHealth = 0.03f;

    [Header("Match Algo Sirve (venta aceptable)")]
    [Range(0f, 1f)] public float okPrestige = 0.04f;
    [Range(0f, 1f)] public float okBoss = 0.03f;
    [Range(0f, 1f)] public float okFinancialHealth = 0.01f;

    [Header("Compras (afectan a un solo stat)")]
    [Range(0f, 1f)] public float marketingBoost = 0.03f;
    [Range(0f, 1f)] public float cateringBoost = 0.04f;
    [Range(0f, 1f)] public float financialHealthBoost = 0.02f;

    [Header("Problemas (penalizaciones)")]
    [Range(0f, 1f)] public float bossIssuePenalty = 0.03f;
    [Range(0f, 1f)] public float prestigeIssuePenalty = 0.02f;
    [Range(0f, 1f)] public float financialHealthPenalty = 0.02f;


    public void MatchIdeal()
    {
        EconomyManager.Instance.Add(50000);
        StatsManager.Instance.ApplySaleOutcome(idealPrestige, idealBoss, idealFinancialHealth);
    }

    public void MatchAlgoSirve()
    {
        EconomyManager.Instance.Add(30000);
        StatsManager.Instance.ApplySaleOutcome(okPrestige, okBoss, okFinancialHealth);
    }

    public void CompraMarketing()
    {
        if (EconomyManager.Instance.TrySpend(3100))
            StatsManager.Instance.ApplyItemTo(StatType.Prestige, marketingBoost);
    }

    public void CompraCatering()
    {
        if (EconomyManager.Instance.TrySpend(3200))
            StatsManager.Instance.ApplyItemTo(StatType.BossApproval, cateringBoost);
    }

    public void ProblemasConElJefe()
    {
        StatsManager.Instance.ApplyItemTo(StatType.BossApproval, -bossIssuePenalty);
    }

    public void ProblemasConElPrestigio()
    {
        StatsManager.Instance.ApplyItemTo(StatType.Prestige, -prestigeIssuePenalty);
    }

    public void SaldarDeuda()
    {
        if (EconomyManager.Instance.TrySpend(3300))
            StatsManager.Instance.ApplyItemTo(StatType.FinancialHealth, financialHealthBoost);
    }

    public void ContraerDeuda()
    {
        StatsManager.Instance.ApplyItemTo(StatType.FinancialHealth, -financialHealthPenalty);
    }
}
