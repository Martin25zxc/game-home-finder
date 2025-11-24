using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoneyDisplay : MonoBehaviour
{
    [Header("Referencias")]
    // LABEL
    [SerializeField] private TextMeshProUGUI amountText;

    //Icon para ver si hacerle animacion
    [SerializeField] private Image icon;

    [Header("Config para Feedback")]
    [SerializeField, Range(0.05f, 2f)] private float countDuration = 0.4f;
    [SerializeField] private AnimationCurve easing = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private Color positiveColor = new(0.15f, 0.8f, 0.15f);
    [SerializeField] private Color negativeColor = new(0.9f, 0.2f, 0.2f);
    [SerializeField] private Color negativeIdleColor = new(0.9f, 0.2f, 0.2f);
    [SerializeField] private Color neutralColor = new(0.15f, 0.7f, 0.15f);

    [Header("Face reaction")]
    [SerializeField] FaceManager faceManager;

    private float currentAmount;
    private Coroutine animCo;
    private bool subscribed;
    private static readonly CultureInfo esAR = CultureInfo.GetCultureInfo("es-AR");

    void Awake()
    {
        if (amountText == null)
            amountText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        if (amountText != null)
        {
            amountText.text = FormatMoney(0);
            amountText.color = neutralColor;
        }

        TryBind();
        if (!subscribed)
            StartCoroutine(BindWhenReady());
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (subscribed && EconomyManager.Instance != null)
            EconomyManager.Instance.OnBalanceChanged -= HandleBalanceChanged;
        subscribed = false;
    }

    void OnDestroy()
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnBalanceChanged -= HandleBalanceChanged;
    }

    IEnumerator BindWhenReady()
    {
        while (!subscribed)
        {
            TryBind();
            yield return null;
        }
    }

    void TryBind()
    {
        if (subscribed || EconomyManager.Instance == null || amountText == null)
            return;

        EconomyManager.Instance.OnBalanceChanged += HandleBalanceChanged;
        subscribed = true;

        currentAmount = EconomyManager.Instance.GetBalance();
        amountText.text = FormatMoney(currentAmount);
        ChangeFace();
    }

    //Reaccion al cambio de balance, cambiando el texto
    void HandleBalanceChanged(float newAmount)
    {
        if (amountText == null) return;

        if (animCo != null) StopCoroutine(animCo);
        var delta = newAmount - currentAmount;
        var tint = delta >= 0 ? positiveColor : negativeColor;

        animCo = StartCoroutine(AnimateValue(currentAmount, newAmount, tint));
        currentAmount = newAmount;
    }

    IEnumerator AnimateValue(float fromAmount, float toAmount, Color tint)
    {
        if (amountText == null) yield break;

        float progressLinear = 0f;
        amountText.color = tint;

        while (progressLinear < 1f)
        {
            if (amountText == null) yield break;

            progressLinear += Time.unscaledDeltaTime / countDuration;
            float progressEased = easing.Evaluate(Mathf.Clamp01(progressLinear));
            long interp = (long)Mathf.Round(Mathf.Lerp(fromAmount, toAmount, progressEased));
            amountText.text = FormatMoney(interp);
            yield return null;
        }

        if (amountText != null)
            amountText.text = FormatMoney(toAmount);

        // Volver a color neutro
        float back = 0f;
        var idleColor = toAmount < 0 ? negativeIdleColor : neutralColor;
        while (back < 1f)
        {
            if (amountText == null) yield break;
            back += Time.unscaledDeltaTime / 0.25f;
            amountText.color = Color.Lerp(tint, idleColor, back);
            yield return null;
        }

        if (amountText != null) amountText.color = idleColor;
        animCo = null;
    }

    private string FormatMoney(float amount)
    {
        float value = amount;
        // C0 sin decimales!
        string formatted = value.ToString("C0", esAR);
        return formatted.Replace("ARS", "").Trim();
    }

    private void ChangeFace()
    {
        if (faceManager == null) return;

        if (currentAmount < 0)
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Alert);
        }
        else if (currentAmount == 0)
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Calm);
        }
        else
        {
            faceManager.SetGeneralState(FaceManager.GeneralState.Happy);
        }
    }
}
