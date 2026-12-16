using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MeeleEnemyClass : MonoBehaviour
{
    public TextMeshProUGUI hptext;
    public MeeleEnemy ME = new();
    public GameObject MC;
    private Animator enemyAnim;
    private float nextAttackTime;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Equals("MeeleCollider"))
        {
            ME.keepMoving = false;
            enemyAnim = GetComponent<Animator>();
            gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
            enemyAnim.SetBool("moving", false);
            enemyAnim.SetBool("atk", true);
        }
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.name.Equals("MeeleCollider") || Time.time < nextAttackTime)
        {
            return;
        }

        if (MC == null) return;

        MainCharacterClass player = MC.GetComponent<MainCharacterClass>();

        if (player == null) return;

        player.TakeDamage(ME.dmg);
        nextAttackTime = Time.time + Mathf.Max(0.1f, ME.atqSpd);
    }

    private void Update()
    {
        if (ME.keepMoving)
        {
            ME.MoveTowardMC();
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name.Equals("MeeleCollider"))
        {
            ME.keepMoving = true;
            enemyAnim.SetBool("moving", true);
            enemyAnim.SetBool("atk", false);
        }
    }

    private void Start()
    {
        ME.setText(hptext);
        ME.setGM(gameObject, MC);
    }

    public void ReduceHp(float dmgDealt)
    {
        if (ME.hp > dmgDealt)
        {
            ME.ReduceHp(dmgDealt);
            return;
        }

        Destroy(gameObject);
        PlayerPrefs.SetInt("kills", PlayerPrefs.GetInt("kills") + 1);
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 1);
    }
}

public class MeeleEnemy : Enemies
{
    public float hp = 200, dmg = 10, atqSpd = 1, spd = 20;
    private TextMeshProUGUI hptext;
    public bool keepMoving = true;
    GameObject enemy, mc;

    public void setText(TextMeshProUGUI hptext)
    {
        this.hptext = hptext;
    }

    public void setGM(GameObject gm, GameObject mc)
    {
        enemy = gm;
        this.mc = mc;
    }

    public override void Atack(MeeleEnemyClass charClass)
    {

    }

    public override void KillMySelf()
    {
        hptext.gameObject.SetActive(false);
        enemy.SetActive(false);
    }

    public override void ReduceHp(float dmgDealt)
    {
        hp -= dmgDealt;
        hptext.text = $"HP: {hp}";
    }

    public override void MoveTowardMC()
    {
        if (enemy.transform.position.x > mc.transform.position.x)
        {
            enemy.GetComponent<Rigidbody2D>().velocity = new Vector2(-spd, enemy.GetComponent<Rigidbody2D>().velocity.y);
        }
        else if (enemy.transform.position.x < mc.transform.position.x)
        {
            enemy.GetComponent<Rigidbody2D>().velocity = new Vector2(spd, enemy.GetComponent<Rigidbody2D>().velocity.y);
        }

        if (enemy.transform.position.y > mc.transform.position.y)
        {
            enemy.GetComponent<Rigidbody2D>().velocity = new Vector2(enemy.GetComponent<Rigidbody2D>().velocity.x, -spd);
        }
        else if (enemy.transform.position.y < mc.transform.position.y)
        {
            enemy.GetComponent<Rigidbody2D>().velocity = new Vector2(enemy.GetComponent<Rigidbody2D>().velocity.x, spd);
        }
    }
}
