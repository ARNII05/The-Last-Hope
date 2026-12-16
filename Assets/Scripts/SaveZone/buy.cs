using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class buy : MonoBehaviour
{
    public GameObject shop;
    public TextMeshProUGUI currDmg, currCritChan, currMaxH,wave, currenthp,coinsText;

    public void Start()
    {
        currDmg.text = "Damage (" + PlayerPrefs.GetFloat("dmg",75).ToString() + " + 5)";
        currMaxH.text = "Max health (" + PlayerPrefs.GetFloat("maxHp",200).ToString() + " + 10)";
        currCritChan.text = "Critical chance (" + PlayerPrefs.GetInt("critChan",5).ToString() + " + 1%)";
        currenthp.text = $"HP: {PlayerPrefs.GetFloat("currHp", 200)}";
        wave.text = $"{PlayerPrefs.GetInt("currentWave",0)}";
        coinsText.text = $"{PlayerPrefs.GetInt("coins",0)}";
    }

    public void buyHeal(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("currHp",extraHeal()+PlayerPrefs.GetFloat("currHp",200));
            currenthp.text = $"HP: {PlayerPrefs.GetFloat("currHp", 200)}";
            reduceCoins(price);
        }
    }

    public float extraHeal()
    {
        float a = 0;
        if (PlayerPrefs.GetFloat("currHp") + (PlayerPrefs.GetFloat("maxHp") * 0.2f) > PlayerPrefs.GetFloat("maxHp"))
        {
            a = PlayerPrefs.GetFloat("currHp") * 0.2f;

            if (a > PlayerPrefs.GetFloat("maxHp"))
            {
                return PlayerPrefs.GetFloat("maxHp");
            }
        }

        return a;
    }

    public void buyDamage(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("dmg", PlayerPrefs.GetFloat("dmg",75) + 5);
            currDmg.text = "Damage (" + PlayerPrefs.GetFloat("dmg",75).ToString() + " + 5)";
            reduceCoins(price);
        }
    }

    public void buyMaxH(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("maxHp", PlayerPrefs.GetFloat("maxHp",200) + 10);
            currMaxH.text = "Max health (" + PlayerPrefs.GetFloat("maxHp",200).ToString() + " + 10)";
            reduceCoins(price);
        }
    }

    public void buyCritChan(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetInt("critChan", PlayerPrefs.GetInt("critChan",5) + 1);
            currCritChan.text = "Critical chance (" + PlayerPrefs.GetInt("critChan",5).ToString() + " + 1%)";
            reduceCoins(price);
        }
    }

    private void reduceCoins(int price)
    {
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") - price);
        coinsText.text = $"{PlayerPrefs.GetInt("coins", 0)}";
    }

    public void hideShop()
    {
        shop.SetActive(false);
    }
}
