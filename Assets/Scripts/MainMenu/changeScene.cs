using UnityEngine;
using UnityEngine.SceneManagement;

public class changeScene : MonoBehaviour
{
    private void Awake()
    {
        // Entering the main menu starts a fresh run.
        // Progress is preserved while moving between ArenaScene and safeZone.
        if (SceneManager.GetActiveScene().name == "mainMenu")
        {
            ResetRunProgress();
        }
    }

    public void goToScene(string sceneName)
    {
        if (sceneName == "mainMenu")
        {
            ResetRunProgress();
        }

        SceneManager.LoadScene(sceneName);
    }

    private static void ResetRunProgress()
    {
        PlayerPrefs.SetInt("currentWave", 1);
        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.Save();
    }

    public void exitGame()
    {
        Application.Quit();
    }
}