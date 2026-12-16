using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Showhp : MonoBehaviour
{
    public TextMeshProUGUI hpText,wave;

    private void Start()
    {
        hpText.text = $"HP: {PlayerPrefs.GetFloat("currHp", 200)}";
        wave.text = $"{PlayerPrefs.GetInt("currentWave", 0)}";
        PlayerPrefs.SetInt("coins", 40);
    }
}
