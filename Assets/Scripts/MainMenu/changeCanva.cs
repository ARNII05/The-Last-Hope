using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class changeCanva : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject controlsMenu;

    private void Start()
    {
        PlayerPrefs.DeleteAll();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void showControls()
    {
        controlsMenu.SetActive(true);
        mainMenu.SetActive(false);
    }

    public void goBack()
    {
        controlsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }
}
