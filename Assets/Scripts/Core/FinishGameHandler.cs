using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Globalization;
public class FinishGameHandler : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;

    [SerializeField] private GameObject losePanel;
    // ToDo revisar por que se buguea al volver a jugar
    [SerializeField] private bool pauseOnEnd = false;

    [Header("Meta")]
    // LABEL
    [SerializeField] private TextMeshProUGUI TargetAmountText;
    [SerializeField] private float TargetBalanceToWin = 30000f;

    private IEnumerator Start()
    {
        while (StatsManager.Instance == null)
            yield return null;

        float value = TargetBalanceToWin;
        string formatted = value.ToString("C0", CultureInfo.GetCultureInfo("es-AR"));
        TargetAmountText.text = formatted.Replace("ARS", "").Trim();
    }
    void Update()
    {
        if (EconomyManager.Instance.GetBalance() >= TargetBalanceToWin)
            TriggerVictory();

        if (StatsManager.Instance.GetPercent01(StatType.Prestige) <= 0f
                  || StatsManager.Instance.GetPercent01(StatType.BossApproval) <= 0f
                  || StatsManager.Instance.GetPercent01(StatType.FinancialHealth) <= 0f)
            TriggerLose();
    }


    private void TriggerVictory()
    { // detener el timer global
        var timer = FindFirstObjectByType<GameCountdownTimer>();
        if (timer != null)
            timer.StopTimer();

        if (victoryPanel != null) victoryPanel.SetActive(true);
        if (pauseOnEnd) Time.timeScale = 0f;
    }

    private void TriggerLose()
    {
        // detener el timer global
        var timer = FindFirstObjectByType<GameCountdownTimer>();
        if (timer != null)
            timer.StopTimer();

        if (losePanel != null) losePanel.SetActive(true);
        if (pauseOnEnd) Time.timeScale = 0f;
    }

    public void Continue()
    {
        if (pauseOnEnd) Time.timeScale = 1f;
        victoryPanel?.SetActive(false);
    }
    public void RestartScene()
    {
        if (pauseOnEnd) Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
