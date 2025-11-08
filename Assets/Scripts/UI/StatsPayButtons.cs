using UnityEngine;

public class StatsPayButtons : MonoBehaviour
{
    public void PayPrestige()
    {
        if (EconomyManager.Instance.TrySpend(3000))
            StatsManager.Instance.ApplyItemTo(StatType.Prestige, 0.1f);
    }
}
