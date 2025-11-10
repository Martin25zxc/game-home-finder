using UnityEngine;
using UnityEngine.SceneManagement;

public class HudManager : MonoBehaviour
{
    public void ExitGame()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void ContinueToMenu()
    {
        SceneManager.LoadScene("VictoryMenu");
    }
}
