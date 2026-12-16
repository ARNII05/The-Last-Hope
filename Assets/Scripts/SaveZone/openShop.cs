using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class openShop : MonoBehaviour
{
    public GameObject shop;
    public GameObject portal;
    public TextMeshProUGUI waveText;

    private bool canLeave;
    private bool sortint;

    private void Start()
    {
        if (waveText != null)
            waveText.text = $"Wave: {PlayerPrefs.GetInt("currentWave", 1)}";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shop") && shop != null)
            shop.SetActive(true);

        if (collision.gameObject.CompareTag("Portal"))
        {
            if (portal != null) portal.SetActive(true);
            canLeave = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shop") && shop != null)
            shop.SetActive(false);

        if (collision.gameObject.CompareTag("Portal") && !sortint)
        {
            if (portal != null) portal.SetActive(false);
            canLeave = false;
        }
    }

    private void Update()
    {
        if (!canLeave || sortint || !Input.GetKeyDown(KeyCode.P)) return;

        sortint = true;

        if (PlayerPrefs.GetInt("completedWaveBlock", 0) == 1)
        {
            PlayerPrefs.SetInt("currentWave", Mathf.Max(1, PlayerPrefs.GetInt("currentWave", 1)) + 1);
            PlayerPrefs.SetInt("completedWaveBlock", 0);
        }

        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("ArenaScene");
    }
}