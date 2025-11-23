using UnityEngine;
using System.Collections;

public class UIFlyToTarget : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private GameObject uiElementPrefab;

    [Tooltip("Destino fijo del vuelo (por ejemplo: icono de dinero).")]
    [SerializeField] private RectTransform targetUI;

    [SerializeField] private float duration = 0.8f;
    [SerializeField] private float curveIntensity = 120f;

    public void FlyFromWorld(Vector3 worldStart)
    {
        StartCoroutine(FlyRoutine(worldStart, targetUI));
        Debug.Log("Start: " + worldStart + " | End: " + targetUI.position);

    }

    private IEnumerator FlyRoutine(Vector3 worldStart, RectTransform uiTarget)
    {
        GameObject obj = Instantiate(uiElementPrefab, canvas.transform);
        RectTransform rt = obj.GetComponent<RectTransform>();

        RectTransform canvasRect = canvas.transform as RectTransform;

        // Convertir posición de mundo a espacio UI
        Vector2 startPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            Camera.main.WorldToScreenPoint(worldStart),
            canvas.worldCamera,
            out startPos
        );
        rt.anchoredPosition = startPos;

        Vector2 endPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(null, uiTarget.position),
            null,
            out endPos
        );


        // Punto de control para curva Bézier
        Vector2 mid = (startPos + endPos) * 0.5f;
        Vector2 randomOffset = new Vector2(
            Random.Range(-curveIntensity, curveIntensity),
            Random.Range(curveIntensity * 0.5f, curveIntensity * 1.2f)
        );
        Vector2 controlPoint = mid + randomOffset;

        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);

            // Suavizado (levemente acelerado)
            p = Mathf.Pow(p, 0.7f);

            Vector2 pos =
                Mathf.Pow(1 - p, 2) * startPos +
                2 * (1 - p) * p * controlPoint +
                Mathf.Pow(p, 2) * endPos;

            rt.anchoredPosition = pos;

            yield return null;
        }

        Destroy(obj);
    }
}
