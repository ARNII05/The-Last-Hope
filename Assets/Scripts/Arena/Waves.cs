using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class Waves : MonoBehaviour
{
    public TextMeshProUGUI waveText,coinCount;
    private int currentWave = 0, enemyCount = 3,buffstats = 3;
    private float option1 = 413.0f, option2 = -533.0f;
    public GameObject enemyPrefab;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
        currentWave = PlayerPrefs.GetInt("currentWave");
        waveText.text = $"{currentWave}";
        coinCount.text = $"{PlayerPrefs.GetInt("coins")}";
        GenerateEnemies();
    }

    private void GenerateEnemies()
    {
        for (int i = 0; i < currentWave*enemyCount; i++)
        {
            GameObject enemy = Instantiate(enemyPrefab);

            enemy.name = $"enemy{i}";

            enemy.transform.position = new Vector2(Random.Range(option1, option2), Random.Range(0, 198));

            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null && enemy.TryGetComponent(out MeeleEnemyClass enemyScript))
            {
                if (currentWave % buffstats == 0 && currentWave!=0)
                {
                    enemyScript.ME.hp += 100;
                }

                enemyScript.MC = player;
            }
        }
    }

    private void Update()
    {
        coinCount.text = $"{PlayerPrefs.GetInt("coins")}";
        if (PlayerPrefs.GetInt("kills") == currentWave * enemyCount)
        {
            if (currentWave%5==0)
            {
                PlayerPrefs.SetInt("currentWave",currentWave);
                SceneManager.LoadScene("safeZone");
                return;
            }
            PlayerPrefs.SetInt("kills", 0);
            currentWave++;
            waveText.text = $"{currentWave}";
            GenerateEnemies();
        }
        Debug.Log(currentWave * enemyCount);
    }
}