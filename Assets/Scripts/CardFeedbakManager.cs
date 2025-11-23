using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardFeedbakManager : MonoBehaviour
{

    Dictionary<string, float> matchValues;
    [SerializeField] Sprite resulItem_greenCheck;
    [SerializeField] Sprite resulItem_blueCheck;
    [SerializeField] Sprite resulItem_redCross;
    [SerializeField] Sprite resulItem_yellowCheck;
    [SerializeField] GameObject parentTransform;
    Image im;

    void Start()
    {
        StartCoroutine(DestroyAfterTime());
    }

    void Update()
    {

    }
    public void SetMatchValues(Dictionary<string, float> values)
    {
        matchValues = values;
        SetIcons();
    }

    private void SetIcons()
    {
        foreach (Transform hijo in parentTransform.transform)
        {
            if (hijo.name == "client") continue;
            im = hijo.Find("resultItem").GetComponent<Image>();
            float value = matchValues[hijo.name];
            if (value == 1f)
            {
                im.sprite = resulItem_greenCheck;
            }
            else if (value == 0f)
            {
                im.sprite = resulItem_redCross;
            }
            else if (value > 1f)
            {
                im.sprite = resulItem_blueCheck;
            }
            else
            {
                im.sprite = resulItem_yellowCheck;
            }
        }
    }
    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
