using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryPrestige : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;
    // ToDo revisar por que se buguea al volver a jugar
    [SerializeField] private bool pauseOnWin = false;

    private StatChannel prestigeChannel;
    private bool hasWon;

    private IEnumerator Start()
    {
        while (StatsManager.Instance == null) yield return null;

        prestigeChannel = StatsManager.Instance.GetChannel(StatType.Prestige);
        if (prestigeChannel != null)
            prestigeChannel.OnValueChanged.AddListener(OnPrestigeChanged);


        if (StatsManager.Instance.GetPercent01(StatType.Prestige) >= 1f)
            TriggerVictory();
    }

    private void OnDestroy()
    {
        if (prestigeChannel != null)
            prestigeChannel.OnValueChanged.RemoveListener(OnPrestigeChanged);
    }

    private void OnPrestigeChanged(int current, int max)
    {
        if (hasWon) return;
        if (current >= max) TriggerVictory();
    }

    private void TriggerVictory()
    {
        hasWon = true;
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
