using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class Waves : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    private int currentWave = 1;
    private const int enemyCount = 3;
    private float option1 = 23.4f, option2 = -171.9f;
    public GameObject enemyPrefab;

    private void Start()
    {
        // A missing value must start at wave 1, never wave 0.
        currentWave = Mathf.Max(1, PlayerPrefs.GetInt("currentWave", 1));
        PlayerPrefs.SetInt("currentWave", currentWave);
        waveText.text = $"Wave: {currentWave}";
        GenerateEnemies();
    }

    private void GenerateEnemies()
    {
        for (int i = 0; i < currentWave * enemyCount; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);
            enemy.name = $"enemy{i}";
            enemy.transform.position = new Vector2(Random.Range(0, randomX()), -52);

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            TextMeshProUGUI hpTextObject = enemy.GetComponentInChildren<TextMeshProUGUI>();

            if (player != null && enemy.TryGetComponent(out MeeleEnemyClass enemyScript))
            {
                enemyScript.MC = player;
                enemyScript.hptext = hpTextObject;
            }
        }
    }

    private float randomX()
    {
        return Random.Range(0, 2) == 0 ? option1 : option2;
    }

    private void Update()
    {
        int requiredKills = currentWave * enemyCount;
        if (PlayerPrefs.GetInt("kills", 0) < requiredKills)
        {
            return;
        }

        if (currentWave % 5 == 0)
        {
            SceneManager.LoadScene("safeZone");
            return;
        }

        PlayerPrefs.SetInt("kills", 0);
        currentWave++;
        PlayerPrefs.SetInt("currentWave", currentWave);
        waveText.text = $"Wave: {currentWave}";
        GenerateEnemies();
    }
}