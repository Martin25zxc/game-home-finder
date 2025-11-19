using UnityEngine;

public class MessageLimiter : MonoBehaviour
{
    [SerializeField] private int maxMessages = 20;


    public void EnforceLimit()
    {
        if (transform.childCount > maxMessages)
        {
            Destroy(transform.GetChild(0).gameObject);
        }
    }

    
}
