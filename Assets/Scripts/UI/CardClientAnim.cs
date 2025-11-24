using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CardClientAnim : MonoBehaviour
{
    [SerializeField] private Image cardClient;
    public void ChangeColor()
    {
        cardClient.color = new Color32(154, 15, 0, 255);
    }

    public IEnumerator countDownAnim()
    {
        float duration = 5.5f;
        float elapsed = 0f;

        Vector3 initialScale = cardClient.transform.localScale;
        // Vector3 targetScale = initialScale * 1.1f;
        float maxScaleFactor = 0.1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float pingPongValue = Mathf.PingPong(Time.time / 3.1f, maxScaleFactor);

            float currentScale = 1f + pingPongValue;
            cardClient.transform.localScale = initialScale * currentScale;
            yield return null;
        }


    }
}
