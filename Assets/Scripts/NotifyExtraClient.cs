using UnityEngine;

public class NotifyExtraClient : MonoBehaviour
{
    [SerializeField] GameObject panelContainer;
    [SerializeField] GameObject notifyCircle;
    [SerializeField] TMPro.TextMeshProUGUI notifyText;
    void Start()
    {
        notifyCircle.SetActive(false);
    }

    void Update()
    {
        int clients = panelContainer.transform.childCount;
        if (clients > 4)
        {
            notifyCircle.SetActive(true);
            notifyText.text = (clients - 4).ToString();
        }
        else
        {
            notifyCircle.SetActive(false);
        }
    }
}
