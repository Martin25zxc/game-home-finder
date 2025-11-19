using TMPro;
using UnityEngine;

public class PhoneSlide : MonoBehaviour
{
    [Header("References")]
    public RectTransform panel;      // MessagePanel
    public GameObject toggleButton;  // Icono cuando está oculto

    public TextMeshProUGUI unreadCountText;
    public TextMeshProUGUI toggleButtonText;

    public GameObject bubleAlert; // Burbuja de notificaciones

    [Header("Animation")]
    public float slideTime = 0.25f;

    private Vector2 shownPos;
    private Vector2 hiddenPos;
    private bool isOpen = false;
    private bool isAnimating = false;

    private int unreadMessages = 0;

    void Start()
    {
        // Posición actual = abierta
        shownPos = panel.anchoredPosition;

        // Fuera de pantalla hacia la izquierda
        hiddenPos = new Vector2(shownPos.x - panel.sizeDelta.x, shownPos.y);
        
        // Comenzar oculta
        panel.anchoredPosition = hiddenPos;
        bubleAlert.SetActive(false);
        SetToggleText(">");
    }

    public void TogglePanel()
    {
        if (isAnimating) return;
        isOpen = !isOpen;

        if (isOpen)
        {

            StartCoroutine(Slide(panel, hiddenPos, shownPos));
            ResetMessageAlert();
        }
        else
        {
            StartCoroutine(Slide(panel, shownPos, hiddenPos));
            SetToggleText(">");
        }
    }

    public void UnreadMessagesAlert()
    {
        if (isOpen || isAnimating) return;

        unreadMessages++;
        bubleAlert.SetActive(true);
  
        unreadCountText.text = unreadMessages.ToString();
    }


    private void ResetMessageAlert()
    {
        unreadMessages = 0;
        bubleAlert.SetActive(false);
        SetAlertText("");
        SetToggleText("<");
    }

    private void SetAlertText(string text)
    {
        unreadCountText.text = text;
    }
    private void SetToggleText(string text)
    {
        toggleButtonText.text = text;
    }

    System.Collections.IEnumerator Slide(RectTransform rect, Vector2 from, Vector2 to)
    {
        isAnimating = true;
        float t = 0f;

        while (t < slideTime)
        {
            t += Time.deltaTime;
            float blend = t / slideTime;

            rect.anchoredPosition = Vector2.Lerp(from, to, blend);
            yield return null;
        }

        rect.anchoredPosition = to;
        isAnimating = false;

    }

}
