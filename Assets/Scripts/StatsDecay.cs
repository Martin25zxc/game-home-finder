using UnityEngine;
using System.Collections;

public class StatsDecay : MonoBehaviour
{
    [Header("Configuracion")]
    [Tooltip("Porcentaje a descontar cada ciclo (por ejemplo 0.05 = 5%)")]
    [Range(0.00f, 1f)] public float percentToReduce = 0.05f;

    [Tooltip("Tiempo entre cada reduccion (en segundos)")]
    public float intervalSeconds = 10f;

    [Tooltip("Si esta activo, se ejecuta automaticamente al iniciar")]
    public bool autoStart = true;

    private Coroutine decayRoutine;

    void Start()
    {
        if (autoStart)
            StartDecay();
    }

    public void StartDecay()
    {
        if (decayRoutine == null)
            decayRoutine = StartCoroutine(DecayRoutine());
    }

    public void StopDecay()
    {
        if (decayRoutine != null)
        {
            StopCoroutine(decayRoutine);
            decayRoutine = null;
        }
    }

    IEnumerator DecayRoutine()
    {
        var stats = StatsManager.Instance;
        if (stats == null)
        {
            Debug.LogWarning("StatsManager.Instance no encontrado, decay detenido.");
            yield break;
        }

        while (true)
        {
            yield return new WaitForSeconds(intervalSeconds);

            StatsManager.Instance.RemovePercent(StatType.Prestige, percentToReduce);
            StatsManager.Instance.RemovePercent(StatType.BossApproval, percentToReduce);
            StatsManager.Instance.RemovePercent(StatType.FinancialHealth, percentToReduce);
        }
    }
}
