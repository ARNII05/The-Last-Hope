using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class Waves : MonoBehaviour
{
    public TextMeshProUGUI waveText;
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

        // A new ArenaScene represents the start of this wave.
        // Kill counts from the previous wave must never leak into it.
        PlayerPrefs.SetInt("kills", 0);

        if (waveText != null)
            waveText.text = $"Wave: {currentWave}";

        GenerateEnemies();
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
            enemy.transform.position = new Vector2(Random.Range(0, randomX()), -52f);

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
        return Random.Range(0, 2) == 0 ? option1 : option2;
    }

    private void Update()
    {
        if (transitionStarted) return;

        int requiredKills = currentWave * enemyCount;
        if (PlayerPrefs.GetInt("kills", 0) < requiredKills) return;

        transitionStarted = true;

        if (currentWave % 5 == 0)
        {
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