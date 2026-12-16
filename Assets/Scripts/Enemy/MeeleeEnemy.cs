using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MeeleEnemyClass : MonoBehaviour
{
    public MeeleEnemy ME = new();
    public GameObject MC;
    private Animator enemyAnim;
    private MainCharacterClass player;
    private bool canAtk = true;
    float dmgDealt = 0;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Equals("MeeleCollider"))
        {
            ME.keepMoving = false;
            enemyAnim = GetComponent<Animator>();
            gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
            enemyAnim.SetBool("moving",false);
            enemyAnim.SetBool("atk", true);
        }

        if (collision.gameObject.TryGetComponent(out MainCharacterClass mc))
        {
            player = mc;
        }
    }

    private IEnumerator atqCd()
    {
        canAtk = false;
        yield return new WaitForSeconds(1);
        canAtk = true;
    }

    private void Update()
    {
        if (ME.keepMoving)
        {
            ME.MoveTowardMC();
        }
        else if(player!=null && canAtk)
        {
            ME.Atack(player);
            StartCoroutine(atqCd());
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
        ME.setGM(gameObject,MC);
    }

    public void ReduceHp(float dmgDealt)
    {
        this.dmgDealt = dmgDealt;
        if (ME.hp > dmgDealt)
        {
            Invoke(nameof(pushBack), 0.3f);
            return;
        }

        Invoke(nameof(destroy), 0.3f);
        PlayerPrefs.SetInt("kills", PlayerPrefs.GetInt("kills") + 1);
       PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins") + 1);
    }

    public void destroy()
    {
        Destroy(gameObject);
    }

    public void pushBack()
    {
        ME.ReduceHp(dmgDealt);
        if (MC.transform.position.x < gameObject.transform.position.x)
        {
            gameObject.transform.position = new Vector2(gameObject.transform.position.x + 20, gameObject.transform.position.y);
        }
        else
        {
            gameObject.transform.position = new Vector2(gameObject.transform.position.x - 20, gameObject.transform.position.y);
        }
    }
}

public class MeeleEnemy : Enemies
{
    public float hp = 200, dmg = 30, atqSpd,spd=25;
    public bool keepMoving = true;
    GameObject enemy,mc;

    public void setGM(GameObject gm,GameObject mc)
    {
        enemy = gm;
        this.mc = mc;
    }

    public override void Atack(MainCharacterClass mc)
    {
        mc.ReduceHp(dmg);
    }

    public void ReduceHp(float dmgDealt)
    {
        hp -= dmgDealt;
        Debug.Log(hp);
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