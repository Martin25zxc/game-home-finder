using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardFeedbakManager : MonoBehaviour
{

    Dictionary<string, float> matchValues;
    [SerializeField] Sprite resulItem_greenCheck;
    [SerializeField] Sprite resulItem_redCross;
    [SerializeField] Sprite resulItem_yellowCheck;
    [SerializeField]GameObject parentTransform;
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
            Debug.Log("Setting icon for " + hijo.name);
            float value = matchValues[hijo.name];
            if (value == 1f)
            {
                // sp.sprite = resulItem_greenCheck;
                im.sprite = resulItem_greenCheck;
            }
            else if (value == 0f)
            {
                // sp.sprite = resulItem_redCross;
                im.sprite = resulItem_redCross;
            }
            else
            {
                // sp.sprite = resulItem_yellowCheck;
                im.sprite = resulItem_yellowCheck;
            }
        }
    }
    private IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(5);
        Destroy(gameObject);
    }
}
