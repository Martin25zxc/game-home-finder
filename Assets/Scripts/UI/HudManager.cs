using UnityEngine;
using UnityEngine.SceneManagement;

public class HudManager : MonoBehaviour
{
    // aca va el panel de renuncia
    public Transform resignPanel;

    public void Resign()
    {
        resignPanel.gameObject.SetActive(true);
    }
    public void CancelResign()
    {
        resignPanel.gameObject.SetActive(false);
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void ContinueToVictoryMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("VictoryMenu");
    }
}
