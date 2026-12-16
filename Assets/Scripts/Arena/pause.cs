using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class pause : MonoBehaviour
{
    public GameObject pauseMenu, controlsMenu;
    private bool gamePaused=false;
    private bool activeMenu = true;

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            if (gamePaused)
            {
                resumeGame();
            }
            else
            {
                Time.timeScale = 0f;
                controlsMenu.SetActive(false);
                pauseMenu.SetActive(true);
            }

            gamePaused = !gamePaused;
        }
    }

    public void mainMenu()
    {
        SceneManager.LoadScene("mainMenu");
    }

    public void betweenMenus()
    {
        activeMenu = !activeMenu;

        pauseMenu.SetActive(activeMenu);
        controlsMenu.SetActive(!activeMenu);
    }

    public void resumeGame()
    {
        Time.timeScale = 1f;
        activeMenu = true;
        controlsMenu.SetActive(false);
        pauseMenu.SetActive(false);
    }
}
