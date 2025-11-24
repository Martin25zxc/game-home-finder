using UnityEngine;

public class StatsPayButtons : MonoBehaviour
{
    public void PayPrestige()
    {
        if (EconomyManager.Instance.TrySpend(3000))
        {
            PlaySound();
            StatsManager.Instance.ApplyItemTo(StatType.Prestige, 0.1f);
        }
    }

    public void PayBossApproval()
    {
        if (EconomyManager.Instance.TrySpend(3000))
        {
            PlaySound();
            StatsManager.Instance.ApplyItemTo(StatType.BossApproval, 0.1f);
        }
    }

    public void PayFinancialHealth()
    {
        if (EconomyManager.Instance.TrySpend(3000))
        {
            PlaySound();
            StatsManager.Instance.ApplyItemTo(StatType.FinancialHealth, 0.1f);
        }
    }

    void PlaySound(){
        SFXManager.Instance.PlaySFX("increase");
    }
}
