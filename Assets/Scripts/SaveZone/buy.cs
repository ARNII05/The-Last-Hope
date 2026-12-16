using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class buy : MonoBehaviour
{
    public GameObject shop;
    public TextMeshProUGUI currDmg;
    public TextMeshProUGUI currMaxH;
    public TextMeshProUGUI currCritChan;

    public void Start()
    {
        currDmg.text = "Damage (" + PlayerPrefs.GetFloat("dmg").ToString() + " + 5)";
        currMaxH.text = "Max health (" + PlayerPrefs.GetFloat("maxHp").ToString() + " + 10)";
        currCritChan.text = "Critical chance (" + PlayerPrefs.GetInt("critChan").ToString() + " + 1%)";
    }
    public void buyHeal(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("currHp", PlayerPrefs.GetFloat("currHp") + PlayerPrefs.GetFloat("maxHp") * 0.2f);
        }
    }

    public void buyDamage(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("dmg", PlayerPrefs.GetFloat("dmg") + 5);
            currDmg.text = "Damage (" + PlayerPrefs.GetFloat("dmg").ToString() + " + 5)";
        }
    }
    public void buyMaxH(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetFloat("maxHp", PlayerPrefs.GetFloat("maxHp") + 10);
            currMaxH.text = "Max health (" + PlayerPrefs.GetFloat("maxHp").ToString() + " + 10)";
        }
    }

    public void buyCritChan(int price)
    {
        if (PlayerPrefs.GetInt("coins") >= price)
        {
            PlayerPrefs.SetInt("critChan", PlayerPrefs.GetInt("critChan") + 1);
            currCritChan.text = "Critical chance (" + PlayerPrefs.GetInt("critChan").ToString() + " + 1%)";
        }
    }

    public void hideShop()
    {
        shop.SetActive(false);
    }
}
