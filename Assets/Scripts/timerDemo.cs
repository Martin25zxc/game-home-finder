using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class timerDemo : MonoBehaviour
{
    Slider slider;
    [SerializeField]
    public float timeLeft = 60f;
    [SerializeField] float deathDuration = 2f;

    bool completed;
    bool destroying;

    void Start()
    {
        slider = GetComponentInChildren<Slider>();
        if (slider != null) slider.maxValue = timeLeft;
    }
    // Update is called once per frame
    void Update()
    {
        if (completed || destroying)
            return;

        timeLeft -= Time.deltaTime;
        if (slider != null)
            slider.value = timeLeft;

        if (timeLeft <= 0f)
        {
            StartCoroutine(DestroyRoutine(true));
        }
    }

    public void CompleteAssignmentAndDispose()
    {
        if (completed || destroying) return;
        completed = true;
        StartCoroutine(DestroyRoutine(false));
    }

    private IEnumerator DestroyRoutine(bool applyPenalty)
    {
        if (destroying) yield break;
        destroying = true;

        float elapsed = 0f;
        var startScale = transform.localScale;
        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Clamp01(elapsed / deathDuration);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, scale);
            yield return null;
        }

        if (applyPenalty)
        {
            StatsManager.Instance.RemovePercent(StatType.Prestige, 0.05f);
            DialogueManager.Instance.ShowRandomFromGroup(DialogueGroup.ClientePerdido);
        }

        Destroy(gameObject);
    }
}
