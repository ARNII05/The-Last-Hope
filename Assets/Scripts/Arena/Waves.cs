using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class Waves : MonoBehaviour
{
    public TextMeshProUGUI waveText;
    private int currentWave = 0, enemyCount = 3;
    private float option1 = 23.4f, option2 = -171.9f;
    public GameObject enemyPrefab;

    private void Start()
    {
        currentWave = PlayerPrefs.GetInt("currentWave");
        waveText.text = $"Wave: {currentWave}";
        GenerateEnemies();
    }

    private void GenerateEnemies()
    {
        for (int i = 0; i < currentWave*enemyCount; i++)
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

    float randomX()
    {
        int random = Random.Range(0, 2);

        if (random == 0)
        {
            return option1;
        }

        return option2;
    }

    private void Update()
    {
        if (PlayerPrefs.GetInt("kills") == currentWave * enemyCount)
        {
            if (currentWave%5==0)
            {
                SceneManager.LoadScene("safeZone");
                return;
            }
            PlayerPrefs.SetInt("kills", 0);
            currentWave++;
            waveText.text = $"Wave: {currentWave}";
            GenerateEnemies();
        }
        Debug.Log(currentWave * enemyCount);
    }
}