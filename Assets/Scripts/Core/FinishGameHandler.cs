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

    [SerializeField] private GameObject animationToDestroy;
    // tag a destruir
    [SerializeField] private string tagToDestroy;

    [Header("Meta")]
    // LABEL
    [SerializeField] private TextMeshProUGUI TargetAmountText;
    [SerializeField] private float TargetBalanceToWin = 30000f;

    [Header("Face reaction")]
    [SerializeField] FaceManager faceManager;
    

    private IEnumerator Start()
    {

        Time.timeScale = 1f;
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

        ChangeFace(StatsManager.Instance.GetPercent01(StatType.Prestige),
                   StatsManager.Instance.GetPercent01(StatType.FinancialHealth),
                   StatsManager.Instance.GetPercent01(StatType.BossApproval));

        if (StatsManager.Instance.GetPercent01(StatType.Prestige) <= 0f
                  || StatsManager.Instance.GetPercent01(StatType.BossApproval) <= 0f
                  || StatsManager.Instance.GetPercent01(StatType.FinancialHealth) <= 0f)
            TriggerLose();
    }


    private void TriggerVictory()
    { // detener el timer global
        // var timer = FindFirstObjectByType<GameCountdownTimer>();
        // if (timer != null)
        //     timer.StopTimer();

        // if (victoryPanel != null) victoryPanel.SetActive(true);
        // if (pauseOnEnd)
        // {
        //     // linea nueva a probar
        //     Destroy(animationToDestroy);
        //     GameObject[] objetos = GameObject.FindGameObjectsWithTag(tagToDestroy);
        //     foreach (GameObject obj in objetos)
        //     {
        //         Destroy(obj);
        //     }

        //     Time.timeScale = 0f;
        // }
        FinishManager.finalResult = 1;
        SceneManager.LoadScene("FinishScene");
    }

    private void TriggerLose()
    {
        // detener el timer global
        // var timer = FindFirstObjectByType<GameCountdownTimer>();
        // if (timer != null)
        //     timer.StopTimer();

        // if (losePanel != null) losePanel.SetActive(true);
        // if (pauseOnEnd) Time.timeScale = 0f;

        FinishManager.finalResult = 3;
        SceneManager.LoadScene("FinishScene");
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

    private void ChangeFace(float currentPrestige, float currentFinance, float currentBossApproval)
    {
        if (faceManager == null) return;
        if (faceManager.isExpressionActive) return;

        if (currentPrestige < 0.15f || currentFinance < 0.15f || currentBossApproval < 0.15f)
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Alert);
        }
        else if
        (currentPrestige < 0.3f || currentFinance < 0.3f || currentBossApproval < 0.3f)
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Tired);
        }
        else if (currentPrestige <= 0.5f || currentFinance <= 0.5f || currentBossApproval <= 0.5f)
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Calm);
        }
        else
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Happy);
        }


    }
}
