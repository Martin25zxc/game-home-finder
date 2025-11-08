using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class timerDemo : MonoBehaviour
{
    Slider slider;
    float timeLeft = 60f;
    float deathDuration = 2f;

    void Start()
    {
        slider = GetComponentInChildren<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft -= Time.deltaTime;
        slider.value = timeLeft;
        if (timeLeft <= 0f)
        {
            StartCoroutine(Destroy());
        }
    }

    private IEnumerator Destroy()
    {
        float elapsed = 0f;
        while (elapsed < deathDuration)
        {
            elapsed += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 0f, elapsed / deathDuration);
            transform.localScale = new Vector3(scale, 1f, scale);
            yield return null;
        }
        yield return null;
        StatsManager.Instance.RemovePercent(StatType.Prestige, 0.05f);
        Destroy(gameObject);
    }
}
