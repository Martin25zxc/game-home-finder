using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class timerDemo : MonoBehaviour
{
    [SerializeField] Slider slider1;
    [SerializeField] Slider slider2;
    [SerializeField]
    float timeLeft = 120f;
    [SerializeField] float deathDuration = 2f;
    [SerializeField] CardClientAnim cardAnim;
    int timeAnterior;

    bool completed;
    bool destroying;

    private FaceManager faceManager;

    void Start()
    {
        if (slider1 != null)
        {
            slider1.maxValue = timeLeft;
            slider1.value = timeLeft;
        }

        if (slider2 != null)
        {
            slider2.maxValue = timeLeft;
            slider2.value = timeLeft;
        }

        timeAnterior = Mathf.FloorToInt(timeLeft);

        faceManager = FindFirstObjectByType<FaceManager>();
    }

    void Update()
    {
        if (completed || destroying)
            return;

        timeLeft -= Time.deltaTime;
        if (timeAnterior != (int)timeLeft)
        {
            StartCoroutine(TimeDiscountAnimatedRoutine(timeAnterior - (int)timeLeft));
            timeAnterior = (int)timeLeft;
        }
        if ((int)timeLeft == 10)
        {
            cardAnim.ChangeColor();
        }
        if ((int)timeLeft == 5)
        {
            StartCoroutine(cardAnim.countDownAnim());
        }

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
    public void PenalyForMatchError()
    {
        StartCoroutine(TimeDiscountAnimatedRoutine(10));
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
        faceManager.ExpressionSad();
        SFXManager.Instance.PlaySFX("angry");
        Destroy(gameObject);
    }
    private IEnumerator TimeDiscountAnimatedRoutine(float tiempo)
    {
        slider1.value = timeLeft;
        slider2.value = Mathf.Lerp(timeLeft + tiempo, timeLeft, 0.1f);
        float scale = 1 + (tiempo / 100f);
        slider1.transform.localScale = new Vector3(scale, scale, 1f);
        yield return new WaitForSeconds(.5f);
        slider1.transform.localScale = Vector3.one;
    }
}
