using UnityEngine;
using UnityEngine.SceneManagement;

public class HudManager : MonoBehaviour
{
    public void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void ContinueToVictoryMenu()
    {
        SceneManager.LoadScene("VictoryMenu");
    }
}
