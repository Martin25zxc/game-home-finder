// Colocá este archivo como StatChannel.cs
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class StatChannel
{
    [Header("Config general")]
    // Mínimo absoluto (0)
    public int min = 0;

    // Máximo absoluto (barra llena)
    public int max = 100;
    // Valor inicial al comenzar la partida 
    public int start = 50;

    [Header("Cortes de estado (porcentaje de 0..1)")]
    [Range(0f, 1f)] public float cutMuyBajo = 0.20f;
    [Range(0f, 1f)] public float cutBajo = 0.40f;
    [Range(0f, 1f)] public float cutIntermedio = 0.60f;
    [Range(0f, 1f)] public float cutAlto = 0.80f;

    [Header("Eventos para UI")]
    public UnityEvent<int, int> OnValueChanged;   // (current, max)
    public UnityEvent<float> OnValue01Changed; // normalizado 0..1
    public UnityEvent<string> OnMoodChanged;

    public int current;
    // default valores
    public StatChannel()
    {
        min = 0;
        max = 100;
        start = 50;

        cutMuyBajo = 0.2f;
        cutBajo = 0.4f;
        cutIntermedio = 0.6f;
        cutAlto = 0.8f;
    }
    public void Initialize()
    {
        current = Mathf.Clamp(start, min, max);
        Notify();
    }

    // Setea el % del stat!, todo en porcentaje (0..1) para pasarse al valor absoluto real.
    public void SetPercent(float p01)
    {
        p01 = Mathf.Clamp01(p01);
        int points = Mathf.RoundToInt(Mathf.Lerp(min, max, p01));
        SetPoints(points);
    }

    // Le suma % al total del stat
    public void AddPercent(float p01)
    {
        p01 = Mathf.Clamp01(p01);
        int delta = Mathf.RoundToInt(p01 * (max - min));
        SetPoints(current + delta);
    }

    // Le resta % al total del stat
    public void RemovePercent(float p01)
    {
        p01 = Mathf.Clamp01(p01);
        int delta = Mathf.RoundToInt(p01 * (max - min));
        SetPoints(current - delta);
    }

    // Manejando absolutos, suma puntos específicos ( “+8 puntos”).
    public void SetPoints(int value)
    {
        // que hace el clamp? Asegura que no se pase de min/max
        current = Mathf.Clamp(value, min, max);
        //SIEMPRE notificar, aunque el valor no cambie.
        Notify();
    }

    public void AddPoints(int points) => SetPoints(current + points);
    public void RemovePoints(int points) => SetPoints(current - points);

    public float Current01() => Mathf.InverseLerp(min, max, current);


    private void Notify()
    {
        float total = Current01();
        OnValueChanged?.Invoke(current, max);
        OnValue01Changed?.Invoke(total);
        OnMoodChanged?.Invoke(MoodLabel(total));
    }

    private string MoodLabel(float total)
    {
        //ToDo ver de implementar enum x stat
        if (total < cutMuyBajo) return "Muy Bajo";
        if (total < cutBajo) return "Bajo";
        if (total < cutIntermedio) return "Neutro";
        if (total < cutAlto) return "Alto";
        return "Muy Alto";
    }
}
