using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StatBarBinder : MonoBehaviour
{
    [Header("¿Qué stat refleja esta barra?")]
    public StatType statType;

    [Header("Referencias UI")]
    public Slider slider;
    public TMP_Text valueTxt;
    public TMP_Text moodTxt; // opcional

    private StatChannel channel;


    private void OnEnable()
    {
        StartCoroutine(InitializeAfterManager());
    }

    private IEnumerator InitializeAfterManager()
    {
        // Espera hasta que exista el manager
        while (StatsManager.Instance == null)
            yield return null; // espera un frame

        channel = StatsManager.Instance.GetChannel(statType);
        if (channel == null)
        {
            Debug.LogWarning($"No se encontró canal para {statType}");
            yield break;
        }

        channel.OnValueChanged.AddListener(UpdateValue);
        channel.OnMoodChanged.AddListener(UpdateMood);

        UpdateValue(channel.current, channel.max);
    }
    private void OnDisable()
    {
        if (channel != null)
        {
            channel.OnValueChanged.RemoveListener(UpdateValue);
            channel.OnMoodChanged.RemoveListener(UpdateMood);
        }
    }

    private void UpdateValue(int current, int max)
    {
        if (slider != null)
        {
            slider.minValue = 0;
            slider.maxValue = max;
            slider.value = current;
        }

        if (valueTxt != null)
            valueTxt.text = $"{current}/{max}";
    }

    private void UpdateMood(string label)
    {
        if (moodTxt != null)
            moodTxt.text = label;
    }
}
