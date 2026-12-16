using TMPro;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static Rigidbody2D rb;
    [SerializeField] private float Speed = 50f;
    public static Vector2 defaultPos = new(-0.454f, -0.476f);
    public static int lives = 3;
    public SpriteRenderer spriteRenderer;
    public MainCharacterClass MC;
    public TextMeshProUGUI actualWeapon;
    public Animator animator;
    public DodmgScript doDmg;
    public GameObject atkCollider;

    private Vector3 attackColliderRightPosition;
    private BoxCollider2D attackBox;
    private float attackBoxRightOffsetX;
    private bool facingLeft;

    private void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();

        if (atkCollider != null)
        {
            attackColliderRightPosition = atkCollider.transform.localPosition;
            attackBox = atkCollider.GetComponent<BoxCollider2D>();
            if (attackBox != null)
            {
                attackBoxRightOffsetX = attackBox.offset.x;
            }
        }

        facingLeft = spriteRenderer != null && spriteRenderer.flipX;
        UpdateAttackColliderDirection();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (animator != null)
            {
                animator.SetTrigger("atk");
            }

            if (MC != null)
            {
                MC.CharAtk();
            }
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            MovePlayer(Speed, true, false, false);
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            MovePlayer(-Speed, true, false, true);
        }
        else
        {
            MovePlayer(0, false, true, facingLeft);
        }
    }

    private void MovePlayer(float vectorX, bool runAnim, bool idleAnim, bool flipX)
    {
        if (vectorX != 0)
        {
            facingLeft = flipX;
            UpdateAttackColliderDirection();
        }

        if (animator != null)
        {
            animator.ResetTrigger("atk");
            animator.SetBool("Run", runAnim);
            animator.SetBool("idle", idleAnim);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = facingLeft;
        }

        if (rb != null)
        {
            rb.velocity = new Vector2(vectorX, rb.velocity.y);
        }
    }

    private void UpdateAttackColliderDirection()
    {
        if (atkCollider == null) return;

        Vector3 position = attackColliderRightPosition;
        position.x = Mathf.Abs(attackColliderRightPosition.x) * (facingLeft ? -1f : 1f);
        atkCollider.transform.localPosition = position;

        if (attackBox != null)
        {
            Vector2 offset = attackBox.offset;
            offset.x = Mathf.Abs(attackBoxRightOffsetX) * (facingLeft ? -1f : 1f);
            attackBox.offset = offset;
        }
    }
}