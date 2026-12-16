using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class Waves : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI coinText;
    public GameObject enemyPrefab;

    private int currentWave = 1;
    private const int enemyCount = 3;
    private const float option1 = 23.4f;
    private const float option2 = -171.9f;
    private bool transitionStarted;

    private void Start()
    {
        currentWave = Mathf.Max(1, PlayerPrefs.GetInt("currentWave", 1));
        PlayerPrefs.SetInt("currentWave", currentWave);
        PlayerPrefs.SetInt("kills", 0);

        // The WavesManagement prefab does not serialize the WaveCount reference.
        if (waveText == null)
        {
            GameObject waveObject = GameObject.Find("WaveCount");
            if (waveObject != null)
                waveText = waveObject.GetComponent<TextMeshProUGUI>();
        }

        if (waveText != null)
            waveText.text = $"Wave: {currentWave}";

        // The CoinCount object in the scene is a plain TMP label, so keep it
        // synchronized with the value awarded when enemies are defeated.
        if (coinText == null)
        {
            GameObject coinObject = GameObject.Find("CoinCount");
            if (coinObject != null)
                coinText = coinObject.GetComponent<TextMeshProUGUI>();
        }
        RefreshCoinCount();

        GenerateEnemies();
    }

    private void RefreshCoinCount()
    {
        if (coinText != null)
            coinText.text = PlayerPrefs.GetInt("coins", 0).ToString();
    }

    private void GenerateEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("Waves: Enemy Prefab is not assigned.", this);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        for (int i = 0; i < currentWave * enemyCount; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.name = $"enemy{i}";
            enemy.transform.position = new Vector2(randomX(), -52f);

            MeeleEnemyClass enemyScript = enemy.GetComponent<MeeleEnemyClass>();
            if (enemyScript == null)
            {
                Debug.LogError("Waves: Enemy Prefab has no MeeleEnemyClass component.", enemy);
                Destroy(enemy);
                continue;
            }

            enemyScript.MC = player;
            enemyScript.hptext = enemy.GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    private float randomX()
    {
        return Random.Range(0, 2) == 0
            ? Random.Range(0f, option1)
            : Random.Range(option2, 0f);
    }

    private void Update()
    {
        RefreshCoinCount();

        if (transitionStarted) return;

        int requiredKills = currentWave * enemyCount;
        if (PlayerPrefs.GetInt("kills", 0) < requiredKills) return;

        transitionStarted = true;

        if (currentWave % 5 == 0)
        {
            // The portal should advance the wave only when this flag is set.
            PlayerPrefs.SetInt("completedWaveBlock", 1);
            PlayerPrefs.SetInt("currentWave", currentWave);
            PlayerPrefs.Save();
            SceneManager.LoadScene("safeZone");
            return;
        }

        currentWave++;
        PlayerPrefs.SetInt("currentWave", currentWave);
        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.Save();

        if (waveText != null)
            waveText.text = $"Wave: {currentWave}";

        GenerateEnemies();
        transitionStarted = false;
    }
}