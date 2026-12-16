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
            animator.SetBool("idle", true);
    }

    public void CharAtk()
    {
        if (!Char.canATQ) return;

        if (atkCollider == null)
        {
            Debug.LogError("MainCharacterClass: Attack Collider reference is missing.", this);
            return;
        }

        BoxCollider2D attackBox = atkCollider.GetComponent<BoxCollider2D>();
        if (attackBox == null || !attackBox.enabled)
        {
            Debug.LogError("MainCharacterClass: Attack Collider needs an enabled BoxCollider2D.", atkCollider);
            return;
        }

        // Lock once per swing, not once per enemy. This allows one swing to hit
        // every enemy overlapping the attack volume.
        Char.canATQ = false;

        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;

        List<Collider2D> hits = new List<Collider2D>();
        attackBox.OverlapCollider(filter, hits);

        Debug.Log($"Player attack: {hits.Count} collider(s) inside attack volume.");

        HashSet<MeeleEnemyClass> damagedEnemies = new HashSet<MeeleEnemyClass>();

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;

            MeeleEnemyClass enemy = hit.GetComponentInParent<MeeleEnemyClass>();
            if (enemy == null || !damagedEnemies.Add(enemy)) continue;

            Debug.Log($"Player attack damaged {enemy.name}.", enemy);
            Char.Atack(enemy);
        }

        if (damagedEnemies.Count == 0)
            Debug.Log("Player attack did not overlap an enemy.");

        StartCoroutine(AtkAgain());
    }

    public void TakeDamage(float damage)
    {
        if (damage > 0 && Char.hp > 0)
            Char.ReduceHp(damage);
    }
}

public class MC : CharactersClass
{
    public float hp = 200f;
    public float atqSpd = 1f;
    public float critRate = 5f;
    public float dmgWCrit;
    public float bonusDmg = 0f;
    public bool canATQ = true;

    private readonly Weapons weapons = new Katana();
    public int equipedWeapon;
    public TextMeshProUGUI hpText;
    private GameObject mainChar;

    public void setTexts(TextMeshProUGUI textReference)
    {
        hpText = textReference;
    }

    public void setGO(GameObject characterObject)
    {
        mainChar = characterObject;
    }

    public void SwapWeapon(TextMeshProUGUI weaponText)
    {
        equipedWeapon = equipedWeapon == 0 ? 1 : 0;
        if (weaponText != null)
            weaponText.text = weapons.showName();
    }

    public override void ReduceHp(float damage)
    {
        if (damage <= 0 || hp <= 0) return;

        hp = Mathf.Max(0f, hp - damage);

        if (hpText != null)
            hpText.text = $"HP: {hp}";

        if (hp <= 0)
            KillMySelf();
    }

    public override void KillMySelf()
    {
        // A death ends the run. Do not carry wave progress into the next one.
        PlayerPrefs.SetInt("currentWave", 1);
        PlayerPrefs.SetInt("kills", 0);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("mainMenu");
    }

    public void Atack(MeeleEnemyClass enemy)
    {
        if (enemy == null) return;

        dmgWCrit = CalculateDamage();
        weapons.reduceHp(enemy, dmgWCrit);
    }

    private float CalculateDamage()
    {
        if (Random.Range(0f, 100f) < critRate)
            return (weapons.doDmg() * 2f) + bonusDmg;

        return weapons.doDmg() + bonusDmg;
    }
}