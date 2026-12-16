using TMPro;
using UnityEngine;

public class MeeleEnemyClass : MonoBehaviour
{
    public TextMeshProUGUI hptext;
    public MeeleEnemy ME = new();
    public GameObject MC;

    private Animator enemyAnim;
    private float nextAttackTime;

    private void Start()
    {
        enemyAnim = GetComponent<Animator>();
        ME.setText(hptext);
        ME.setGM(gameObject, MC);

        if (hptext != null)
            hptext.text = $"HP: {ME.hp}";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name != "MeeleCollider") return;

        ME.keepMoving = false;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body != null) body.velocity = Vector2.zero;

        if (enemyAnim != null)
        {
            enemyAnim.SetBool("moving", false);
            enemyAnim.SetBool("atk", true);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        // Keep the existing player-hit collider convention.
        if (collision.name != "MeeleCollider" || Time.time < nextAttackTime || MC == null)
            return;

        MainCharacterClass player = MC.GetComponent<MainCharacterClass>();
        if (player == null) return;

        player.TakeDamage(ME.dmg);
        nextAttackTime = Time.time + Mathf.Max(0.1f, ME.atqSpd);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name != "MeeleCollider") return;

        ME.keepMoving = true;
        if (enemyAnim != null)
        {
            enemyAnim.SetBool("moving", true);
            enemyAnim.SetBool("atk", false);
        }
    }

    private void Update()
    {
        if (ME.keepMoving)
            ME.MoveTowardMC();
    }

    public void ReduceHp(float dmgDealt)
    {
        if (dmgDealt <= 0 || ME.hp <= 0) return;

        ME.ReduceHp(dmgDealt);

        if (ME.hp > 0) return;

        // Count a kill exactly once, then remove the enemy.
        PlayerPrefs.SetInt("kills", PlayerPrefs.GetInt("kills", 0) + 1);
        PlayerPrefs.SetInt("coins", PlayerPrefs.GetInt("coins", 0) + 1);
        Destroy(gameObject);
    }
}

public class MeeleEnemy : Enemies
{
    public float hp = 200f;
    public float dmg = 10f;
    public float atqSpd = 1f;
    public float spd = 20f;

    private TextMeshProUGUI hptext;
    public bool keepMoving = true;

    private GameObject enemy;
    private GameObject mc;

    public void setText(TextMeshProUGUI textReference)
    {
        hptext = textReference;
    }

    public void setGM(GameObject enemyObject, GameObject playerObject)
    {
        enemy = enemyObject;
        mc = playerObject;
    }

    public override void KillMySelf()
    {
        if (enemy != null)
            Object.Destroy(enemy);
    }

    public override void ReduceHp(float dmgDealt)
    {
        if (dmgDealt <= 0 || hp <= 0) return;

        hp = Mathf.Max(0f, hp - dmgDealt);

        if (hptext != null)
            hptext.text = $"HP: {hp}";
    }

    public override void MoveTowardMC()
    {
        if (enemy == null || mc == null) return;

        Rigidbody2D body = enemy.GetComponent<Rigidbody2D>();

        // The current Enemy prefab has no Rigidbody2D. Move the transform in
        // that case so the enemy can still chase the player instead of standing still.
        if (body == null)
        {
            enemy.transform.position = Vector2.MoveTowards(
                enemy.transform.position,
                mc.transform.position,
                spd * Time.deltaTime);
            return;
        }

        Vector2 direction = ((Vector2)mc.transform.position - body.position).normalized;
        body.velocity = direction * spd;
    }
}