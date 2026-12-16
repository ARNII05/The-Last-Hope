using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        if (animator != null)
        {
            animator.SetBool("idle", true);
        }
    }

    public void CharAtk()
    {
        if (!Char.canATQ || atkCollider == null)
        {
            return;
        }

        BoxCollider2D attackBox = atkCollider.GetComponent<BoxCollider2D>();
        if (attackBox == null)
        {
            Debug.LogError("Attack Collider needs a BoxCollider2D.", atkCollider);
            return;
        }

        Bounds bounds = attackBox.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            bounds.center,
            bounds.size,
            atkCollider.transform.eulerAngles.z
        );

        Debug.Log($"Player attack check: center={bounds.center}, size={bounds.size}, colliders found={hits.Length}.");

        HashSet<MeeleEnemyClass> enemies = new();

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            MeeleEnemyClass enemy = hit.GetComponentInParent<MeeleEnemyClass>();
            if (enemy != null && enemies.Add(enemy))
            {
                Debug.Log($"Player attack hit enemy: {enemy.name}.", enemy);
                Char.Atack(enemy);
            }
        }

        if (hits.Length > 0 && enemies.Count == 0)
        {
            Debug.Log("Player attack collider overlapped objects, but none had MeeleEnemyClass in their parents.");
        }

        if (enemies.Count > 0)
        {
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
    public float hp = 200, atqSpd = 1, critRate = 5, dmgWCrit, bonusDmg = 0;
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
        if (hpText != null)
        {
            hpText.text = $"HP: {hp}";
        }

        if (hp <= 0)
        {
            KillMySelf();
        }
    }

    public override void KillMySelf()
    {
        SceneManager.LoadScene("mainMenu");
    }

    public override void Atack(MeeleEnemyClass charClass)
    {
        if (!canATQ || charClass == null) return;

        canATQ = false;
        dmgWCrit = doCrit();
        weapons.reduceHp(charClass, dmgWCrit);
    }

    private float doCrit()
    {
        if (Random.Range(0, 100) < critRate)
        {
            return (weapons.doDmg() * 2) + bonusDmg;
        }

        return weapons.doDmg() + bonusDmg;
    }
}