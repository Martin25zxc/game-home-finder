using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishGameHandler : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;
    // ToDo revisar por que se buguea al volver a jugar
    [SerializeField] private bool pauseOnWin = false;

    private IEnumerator Start()
    {
        while (StatsManager.Instance == null)
            yield return null;

    }
    void Update()
    {
        if (StatsManager.Instance.GetPercent01(StatType.Prestige) >= 1f
                  && StatsManager.Instance.GetPercent01(StatType.BossApproval) >= 1f
                  && StatsManager.Instance.GetPercent01(StatType.FinancialHealth) >= 1f)
            TriggerVictory();
    }


    private void TriggerVictory()
    { // detener el timer global
        var timer = FindFirstObjectByType<GameCountdownTimer>();
        if (timer != null)
            timer.StopTimer();

        if (victoryPanel != null) victoryPanel.SetActive(true);
        if (pauseOnWin) Time.timeScale = 0f;
    }

    public void Continue()
    {
        if (pauseOnWin) Time.timeScale = 1f;
        victoryPanel?.SetActive(false);
    }
    public void RestartScene()
    {
        if (pauseOnWin) Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
