using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameCountdownTimer : MonoBehaviour
{
    [Header("Tiempo")]
    [SerializeField] private float totalSeconds = 300f;
    [SerializeField] private bool autoStart = true;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private GameObject losePanel;
    //estaria bueno ponerlo, pero creo que buguea todoo 
    [SerializeField] private bool pauseOnLose = false;

    private float remaining;
    private bool running;
    private bool finished;

    void Start()
    {
        remaining = totalSeconds;
        UpdateText();

        if (losePanel != null)
            losePanel.SetActive(false);

        running = autoStart;
    }

    void Update()
    {
        if (!running || finished) return;

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            UpdateText();
            TriggerLose();
            return;
        }

        UpdateText();
    }

    private void UpdateText()
    {
        if (amountText == null) return;

        int secs = Mathf.CeilToInt(remaining);
        int minutes = secs / 60;
        int seconds = secs % 60;

        amountText.text = $"{minutes:00}:{seconds:00}";
    }

    private void TriggerLose()
    {
        if (finished) return;
        finished = true;
        running = false;

        if (losePanel != null)
            losePanel.SetActive(true);

        if (pauseOnLose)
            Time.timeScale = 0f;
    }

    public void StartTimer()
    {
        if (finished) return;
        running = true;
    }

    public void StopTimer()
    {
        running = false;
    }
}
