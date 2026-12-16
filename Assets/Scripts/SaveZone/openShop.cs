using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class openShop : MonoBehaviour
{
    public GameObject shop, portal;
    public TextMeshProUGUI waveText;
    private bool canLeave;
    private bool sortint=false;

    private void Start()
    {
        PlayerPrefs.DeleteAll();
        waveText.text = $"Wave: {PlayerPrefs.GetInt("currentWave", 0)}";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shop"))
        {
            shop.SetActive(true);
        }

        if (collision.gameObject.CompareTag("Portal"))
        {
            portal.SetActive(true);
            canLeave = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shop"))
        {
            shop.SetActive(false);
        }

        if (collision.gameObject.CompareTag("Portal") && sortint==false)
        {
            portal.SetActive(false);
            canLeave = false;
        }
    }

    private void FixedUpdate()
    {
        if (canLeave)
        {
            if (Input.GetKey(KeyCode.P))
            {
                PlayerPrefs.SetInt("currentWave", PlayerPrefs.GetInt("currentWave")+1);
                SceneManager.LoadScene("ArenaScene");
                sortint = true;
            }
        }
    }
}
