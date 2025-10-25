using UnityEngine;

public struct MatchResult
{
    public bool ok;
    public int scorePercent;
    public string reason;
}

public static class SimpleMatchEvaluator
{
    // ToDo Evalúa SOLO presupuesto y ambientes.
    public static MatchResult Evaluate(ClientCardUI c, PropertySlotUI p)
    {
        if (p.price > c.maxBudget)
        {
            return new MatchResult
            {
                ok = false,
                scorePercent = 0,
                reason = "Supera presupuesto"
            };
        }

        if (p.rooms < c.minRooms)
        {
            return new MatchResult
            {
                ok = false,
                scorePercent = 0,
                reason = $"Requiere al menos {c.minRooms} ambientes"
            };
        }

        // Pasa ambas condiciones
        return new MatchResult
        {
            ok = true,
            scorePercent = 100,
            reason = ""
        };
    }
}
