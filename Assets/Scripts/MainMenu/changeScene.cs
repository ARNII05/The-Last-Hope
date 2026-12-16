using UnityEngine;
using UnityEngine.SceneManagement;

public class changeScene : MonoBehaviour
{
    private void Awake()
    {
        if (SceneManager.GetActiveScene().name == "mainMenu")
            ResetRunProgress();
    }

    public void goToScene(string sceneName)
    {
        if (sceneName == "mainMenu")
            ResetRunProgress();

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    private static void ResetRunProgress()
    {
        PlayerPrefs.SetInt("currentWave", 1);
        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.SetInt("completedWaveBlock", 0);
        PlayerPrefs.Save();
    }

    public void exitGame()
    {
        Application.Quit();
    }
}