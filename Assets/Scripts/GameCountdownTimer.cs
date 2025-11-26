using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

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
        FinishManager.finalResult = 2;
        SceneManager.LoadScene("FinishScene");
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
    public void AddTime(float seconds)
    {
        if (finished) return;
        remaining += seconds;
        if (remaining > totalSeconds)
            remaining = totalSeconds;
        UpdateText();

        StartCoroutine(FlashColor(Color.green, 0.25f));
    }

    private IEnumerator FlashColor(Color tint, float duration)
    {
        if (amountText == null) yield break;

        Color original = amountText.color;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            amountText.color = Color.Lerp(tint, original, t);
            yield return null;
        }

        amountText.color = original;
    }

    public float GetRemainingTime() => remaining;
}
