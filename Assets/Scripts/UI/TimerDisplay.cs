using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeDisplay : MonoBehaviour
{
    public static TimeDisplay Instance;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI amountText;

    [Header("Colores")]
    [SerializeField] private Color flashGreen = new(0.4f, 1f, 0.4f);  // verde fuerte (flash)
    [SerializeField] private Color highlightGreen = new(0.2f, 0.9f, 0.2f); // verde suave
    [SerializeField] private Color baseRed = new(1f, 0.3f, 0.3f); // color neutro del timer (rojo)

    [Header("Animación")]
    [SerializeField] private float animDuration = 0.35f;
    [SerializeField] private AnimationCurve easing = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Coroutine animCo;

    private void Awake()
    {
        Instance = this;
        if (amountText == null)
            amountText = GetComponent<TextMeshProUGUI>();

        amountText.color = baseRed;
    }

    /// <summary>
    /// Efecto de animación de tiempo agregado
    /// </summary>
    public void AnimateAddTime(float fromSeconds, float toSeconds)
    {
        if (animCo != null)
            StopCoroutine(animCo);

        animCo = StartCoroutine(AnimateValue(fromSeconds, toSeconds));
    }

    private IEnumerator AnimateValue(float from, float to)
    {
        amountText.color = flashGreen;
        yield return new WaitForSecondsRealtime(0.05f);

        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / animDuration;
            float eased = easing.Evaluate(Mathf.Clamp01(t));

            float interp = Mathf.Lerp(from, to, eased);
            amountText.text = FormatTime(interp);
            //ir apagando un poco
            amountText.color = Color.Lerp(highlightGreen, baseRed, t * 0.3f);

            yield return null;
        }

        // asegura valor final
        amountText.text = FormatTime(to);

        //  Vuelta total al rojo
        float back = 0f;
        while (back < 1f)
        {
            back += Time.unscaledDeltaTime / 0.25f;
            amountText.color = Color.Lerp(highlightGreen, baseRed, back);
            yield return null;
        }

        amountText.color = baseRed;
        animCo = null;
    }

    private string FormatTime(float seconds)
    {
        int secs = Mathf.CeilToInt(seconds);
        int min = secs / 60;
        int sec = secs % 60;
        return $"{min:00}:{sec:00}";
    }
}
