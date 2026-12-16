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

    private void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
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
            MovePlayer(0, false, true, spriteRenderer != null && spriteRenderer.flipX);
        }
    }

    private void MovePlayer(float vectorX, bool runAnim, bool idleAnim, bool flipX)
    {
        if (animator != null)
        {
            animator.ResetTrigger("atk");
            animator.SetBool("Run", runAnim);
            animator.SetBool("idle", idleAnim);
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = flipX;
        }

        if (rb != null)
        {
            rb.velocity = new Vector2(vectorX, rb.velocity.y);
        }
    }
}