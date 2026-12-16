using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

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
        Char.setGO(gameObject);
    }

    private IEnumerator AtkAgain()
    {
        yield return new WaitForSeconds(Char.atqSpd);
        Char.canATQ = true;
        animator.SetBool("idle", true);
    }

    public void CharAtk(List<MeeleEnemyClass> GO)
    {
        if (!Char.canATQ) return;
        for (int i = 0; i < GO.Count; i++)
        {
            if (GO[i] == null) continue;

            Char.Atack(GO[i]);
            StartCoroutine(AtkAgain());
        }
    }

    public void TakeDamage(float damage)
    {
        if (damage > 0 && Char.hp > 0)
        {
            Char.ReduceHp(damage);
        }
    }
}

public class MC : CharactersClass
{
    public float hp = 200, atqSpd = 1,critRate = 5,dmgWCrit,bonusDmg = 0;
    public bool canATQ = true;
    private Weapons weapons = new Katana();
    public int equipedWeapon;
    public TextMeshProUGUI hpText;
    private GameObject mainChar;

    public MC()
    {

    }

    public void setTexts(TextMeshProUGUI hptext)
    {
        hpText = hptext;
    }

    public void setGO(GameObject go)
    {
        mainChar = go;
    }

    public void SwapWeapon(TextMeshProUGUI weapon)
    {
        equipedWeapon = equipedWeapon == 0 ? 1 : 0;
        weapon.text = weapons.showName();
    }

    public override void ReduceHp(float dmgDealt)
    {
        if (dmgDealt <= 0 || hp <= 0) return;

        hp = Mathf.Max(0, hp - dmgDealt);
        hpText.text = $"HP: {hp}";

        if (hp <= 0)
        {
            KillMySelf();
        }
    }

    public override void KillMySelf()
    {
        hpText.gameObject.SetActive(false);
        mainChar.SetActive(false);
    }

    public override void Atack(MeeleEnemyClass charClass)
    {
        canATQ = false;
        dmgWCrit = doCrit();
        weapons.reduceHp(charClass, dmgWCrit);
    }

    private float doCrit()
    {
        if (Random.Range(0,100) <= critRate) return (weapons.doDmg() * 2)+bonusDmg;

        return weapons.doDmg();
    }
}
