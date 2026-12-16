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
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            if (body != null)
            {
                body.velocity = Vector2.zero;
            }

            if (enemyAnim != null)
            {
                enemyAnim.SetBool("moving", false);
                enemyAnim.SetBool("atk", true);
            }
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
            if (enemyAnim != null)
            {
                enemyAnim.SetBool("moving", true);
                enemyAnim.SetBool("atk", false);
            }
        }
    }

    private void Start()
    {
        ME.setText(hptext);
        ME.setGM(gameObject, MC);
    }

    public void ReduceHp(float dmgDealt)
    {
        if (dmgDealt <= 0 || ME.hp <= 0)
        {
            return;
        }

        ME.ReduceHp(dmgDealt);

        if (ME.hp <= 0)
        {
            PlayerPrefs.SetInt("kills", PlayerPrefs.GetInt("kills") + 1);
            PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 1);
            Destroy(gameObject);
        }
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
        if (hptext != null)
        {
            hptext.gameObject.SetActive(false);
        }

        if (enemy != null)
        {
            enemy.SetActive(false);
        }
    }

    public override void ReduceHp(float dmgDealt)
    {
        if (dmgDealt <= 0 || hp <= 0)
        {
            return;
        }

        hp = Mathf.Max(0, hp - dmgDealt);

        if (hptext != null)
        {
            hptext.text = $"HP: {hp}";
        }
    }

    public override void MoveTowardMC()
    {
        if (enemy == null || mc == null)
        {
            return;
        }

        Rigidbody2D body = enemy.GetComponent<Rigidbody2D>();
        if (body == null)
        {
            return;
        }

        Vector2 velocity = body.velocity;

        if (enemy.transform.position.x > mc.transform.position.x)
        {
            velocity.x = -spd;
        }
        else if (enemy.transform.position.x < mc.transform.position.x)
        {
            velocity.x = spd;
        }

        if (enemy.transform.position.y > mc.transform.position.y)
        {
            velocity.y = -spd;
        }
        else if (enemy.transform.position.y < mc.transform.position.y)
        {
            velocity.y = spd;
        }

        body.velocity = velocity;
    }
}
