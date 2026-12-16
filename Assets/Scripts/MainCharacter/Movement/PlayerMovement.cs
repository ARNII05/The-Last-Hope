using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static Rigidbody2D rb;
    private float Speed = 50f;
    public static Vector2 defaultPos = new(-0.454f, -0.476f);
    public static int lives = 3;
    public SpriteRenderer spriteRenderer;
    public MainCharacterClass MC;
    public TextMeshProUGUI actualWeapon;
    public Animator animator;
    public DodmgScript doDmg;
    public GameObject atkCollider;

    void Start()
    {
        Application.targetFrameRate = 60;
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            animator.SetTrigger("atk");
            //atkCollider.SetActive(true);
            if (doDmg.isTrigger)
            {
                MC.CharAtk(doDmg.enemiesInTrigger);
            }
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            movePlayer(Speed, rb.velocity.y,true,false,false);
            //atkCollider.transform.position = new Vector2 (gameObject.transform.position.x + 10, gameObject.transform.position.y);
        }
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            movePlayer(-Speed, rb.velocity.y,true,false, true);
            //atkCollider.transform.position = new Vector2(gameObject.transform.position.x - 40, gameObject.transform.position.y);
        }
        else
        {
            movePlayer(0, rb.velocity.y, false, true, spriteRenderer.flipX);
            animator.SetBool("atk", false);
        }
    }

    private void movePlayer(float vectorX, float vectorY,bool runAnim, bool idleAnim, bool flipX)
    {
        animator.ResetTrigger("atk");
        spriteRenderer.flipX = flipX;
        rb.velocity = new Vector2(vectorX, vectorY);
        animator.SetBool("Run", runAnim);
        animator.SetBool("idle", idleAnim);
    }
}