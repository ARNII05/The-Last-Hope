using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class MainCharacterClass : MonoBehaviour
{
    public MC Char = new();
    public TextMeshProUGUI hpText;
    public Animator animator;
    public GameObject atkCollider;
    public DodmgScript doDmg;

    private void Start()
    {
        Char.setTexts(hpText);
        Char.setStats();
    }

    private IEnumerator AtkAgain()
    {
        yield return new WaitForSeconds(Char.atqSpd);
        Char.canATQ = true;
        animator.SetBool("idle", true);
    }

    public void ReduceHp(float dmgDealt)
    {
        if (Char.hp>dmgDealt)
        {
            PlayerPrefs.SetFloat("currHp",Char.hp);
            Char.ReduceHp(dmgDealt);
            return;
        }

        Destroy(gameObject);
        SceneManager.LoadScene("mainMenu");
    }

    public void CharAtk(List<MeeleEnemyClass> GO)
    {
        if (!Char.canATQ) return;
        for (int i = 0; i < GO.Count; i++)
        {
            Char.Atack(GO[i]);
            StartCoroutine(AtkAgain());
        }
    }
}

public class MC : CharactersClass
{
    public float hp, maxHp = 200, atqSpd = 1, critRate = 5, dmgWCrit;
    public bool canATQ = true;
    private Katana weapons = new Katana();
    public int equipedWeapon;
    public TextMeshProUGUI hpText;

    public MC()
    {
       hp = maxHp;
    }

    public void setStats()
    {
        hp = PlayerPrefs.GetFloat("currHp",hp);
        maxHp = PlayerPrefs.GetFloat("maxHp", 200);
        critRate = PlayerPrefs.GetInt("critChan", 5);
        weapons.setDmg(PlayerPrefs.GetFloat("dmg", weapons.doDmg()));
        hpText.text = $"HP: {hp}";
    }

    public void setTexts(TextMeshProUGUI hptext)
    {
        hpText = hptext;
    }

    public void SwapWeapon(TextMeshProUGUI weapon)
    {
        equipedWeapon = equipedWeapon == 0 ? 1 : 0;
        weapon.text = weapons.showName();
    }

    public override void ReduceHp(float dmgDealt)
    {
        if (hp >= dmgDealt)
        {
            hp -= dmgDealt;
            hpText.text = $"HP: {hp}";
            return;
        }
    }

    public override void Atack(MeeleEnemyClass charClass)
    {
        canATQ = false;
        dmgWCrit = doCrit();
        weapons.reduceHp(charClass,dmgWCrit);
    }

    private float doCrit()
    {
        if (Random.Range(0,100) <= critRate) return weapons.doDmg() * 2;
        
        return weapons.doDmg();
    }
}