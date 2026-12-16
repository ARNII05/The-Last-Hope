using UnityEngine;
using UnityEngine.SceneManagement;

public class pause : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject controlsMenu;

    private bool gamePaused;
    private bool activeMenu = true;

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (gamePaused)
        {
            resumeGame();
        }
        else
        {
            Time.timeScale = 0f;
            if (controlsMenu != null) controlsMenu.SetActive(false);
            if (pauseMenu != null) pauseMenu.SetActive(true);
            gamePaused = true;
        }
    }

    public void mainMenu()
    {
        ResetRunProgress();
        Time.timeScale = 1f;
        SceneManager.LoadScene("mainMenu");
    }

    public void betweenMenus()
    {
        activeMenu = !activeMenu;

        if (pauseMenu != null) pauseMenu.SetActive(activeMenu);
        if (controlsMenu != null) controlsMenu.SetActive(!activeMenu);
    }

    public void resumeGame()
    {
        Time.timeScale = 1f;
        gamePaused = false;
        activeMenu = true;

        if (controlsMenu != null) controlsMenu.SetActive(false);
        if (pauseMenu != null) pauseMenu.SetActive(false);
    }

    private static void ResetRunProgress()
    {
        PlayerPrefs.SetInt("currentWave", 1);
        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.SetInt("completedWaveBlock", 0);
        PlayerPrefs.Save();
    }
}