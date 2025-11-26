using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinishManager : MonoBehaviour
{

    [SerializeField] private Sprite victoryImage;
    [SerializeField] private Sprite esclavoImage;
    [SerializeField] private Sprite puenteImage;
    [SerializeField] SpriteRenderer sr;
    [SerializeField] TMPro.TextMeshProUGUI resultText;
    [SerializeField] GameObject panelText;
    [SerializeField] Button buttonRestart;
    private Sprite spriteSeleccionado;
    [SerializeField] public static int finalResult = 0;
    string textVictory = "Ganaste:\nllegaste a juntar suficiente dinero y abrise tu propia inmobiliaria";
    string textEsclavo = "Perdiste:\nno lograste juntar suficiente dinero y trabajas de por vida para tu jefe esclavizador";
    string textPuente = "Perdiste:\nte despidieron y ahora estas en la calle sin trabajo ni dinero";
    string textSeleccionado = "";
    float timer = 0f;
    bool rutinaIniciada = false;

    void Awake()
    {
        resultText.text = "";
        switch (finalResult)
        {
            case 1:
                spriteSeleccionado = victoryImage;
                textSeleccionado = textVictory;
                break;
            case 2:
                spriteSeleccionado = esclavoImage;
                textSeleccionado = textEsclavo;
                break;
            case 3:
                spriteSeleccionado = puenteImage;
                textSeleccionado = textPuente;
                break;
            default:
                break;
        }
        sr.sprite = spriteSeleccionado;
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 4f && !rutinaIniciada)
        {
            panelText.SetActive(true);
            StartCoroutine(CompleteTextRoutine());
        }
    }

    IEnumerator CompleteTextRoutine()
    {
        rutinaIniciada = true;
        resultText.text = "";
        foreach (char c in textSeleccionado)
        {
            resultText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
        buttonRestart.gameObject.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
