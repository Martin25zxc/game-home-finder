using UnityEngine;

public class MessageManager : MonoBehaviour
{
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject messagePrefab;

   [SerializeField] private Transform phoneSlideTransform; 

    public void CreateMessage(string messageText)
    {
        if (messagePrefab != null && contentParent != null)
        {
            GameObject newMessage = Instantiate(messagePrefab, contentParent);
            MessageUI messageUI = newMessage.GetComponent<MessageUI>();
            if (messageUI != null)
            {
                messageUI.SetMessage(messageText);
                contentParent.GetComponent<MessageLimiter>().EnforceLimit();
                phoneSlideTransform.GetComponent<PhoneSlide>().UnreadMessagesAlert();

            }
        }
    }

    public void CreateReview(string messageText, int rating)
    {
        if (messagePrefab != null && contentParent != null)
        {
            GameObject newMessage = Instantiate(messagePrefab, contentParent);
            MessageUI messageUI = newMessage.GetComponent<MessageUI>();
            if (messageUI != null)
            {
                messageUI.SetMessage(messageText, rating);
                contentParent.GetComponent<MessageLimiter>().EnforceLimit();
                phoneSlideTransform.GetComponent<PhoneSlide>().UnreadMessagesAlert();

            }
        }
    }
}
