using UnityEngine;

public class ButtonTest : MonoBehaviour
{
    [SerializeField] MessageManager messageManager;

    public void MessageTest()
    {
        if (messageManager != null)
        {
            //messageManager.CreateMessage("la casa era horrible");
            messageManager.CreateReview("la casa era horrible y el que me atendio tenia cara de boludo", 1);
        }
    }
}
