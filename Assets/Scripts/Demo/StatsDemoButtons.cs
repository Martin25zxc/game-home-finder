using UnityEngine;

public class StatsDemoButtons : MonoBehaviour
{
    [Header("Match Ideal (venta perfecta)")]
    [Range(0f, 1f)] public float idealPrestige = 0.08f;
    [Range(0f, 1f)] public float idealBoss = 0.05f;

    [Header("Match Algo Sirve (venta aceptable)")]
    [Range(0f, 1f)] public float okPrestige = 0.04f;
    [Range(0f, 1f)] public float okBoss = 0.03f;

    [Header("Compras (afectan a un solo stat)")]
    [Range(0f, 1f)] public float marketingBoost = 0.03f;
    [Range(0f, 1f)] public float cateringBoost = 0.04f;

    [Header("Problemas (penalizaciones)")]
    [Range(0f, 1f)] public float bossIssuePenalty = 0.03f;
    [Range(0f, 1f)] public float prestigeIssuePenalty = 0.02f;


    public void MatchIdeal()
    {
        StatsManager.Instance.ApplySaleOutcome(idealPrestige, idealBoss);
    }

    public void MatchAlgoSirve()
    {
        StatsManager.Instance.ApplySaleOutcome(okPrestige, okBoss);
    }

    public void CompraMarketing()
    {
        StatsManager.Instance.ApplyItemTo(StatType.Prestige, marketingBoost);
    }

    public void CompraCatering()
    {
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
}
