using TMPro;
using UnityEngine;

public class Showhp : MonoBehaviour
{
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI wave;

    private void Start()
    {
        if (hpText != null)
            hpText.text = $"HP: {PlayerPrefs.GetFloat("currHp", 200f)}";

        if (wave != null)
            wave.text = $"{PlayerPrefs.GetInt("currentWave", 1)}";

        // Grant starting coins only once; do not overwrite money on each visit.
        if (!PlayerPrefs.HasKey("coins"))
        {
            PlayerPrefs.SetInt("coins", 40);
            PlayerPrefs.Save();
        }
    }
}