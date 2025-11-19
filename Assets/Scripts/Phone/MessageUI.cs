using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textDisplay;


   
   public void SetMessage(string message)
    {
       Debug.Log("Setting message: " + message);
       if (textDisplay != null)
       {
           textDisplay.text = message;
       }
   }
   public void SetMessage(string message, int rating)
   {
       Debug.Log("Setting message: " + message + " with rating: " + rating);
       if (textDisplay != null)
       {
           textDisplay.text = message + "\n" + rating.ToString()+"/5";
       }
   }
}
