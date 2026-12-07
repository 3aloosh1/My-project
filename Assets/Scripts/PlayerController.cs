
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpHeight;

    public KeyCode Spacebar;
    public KeyCode L;
    public KeyCode R;

    public Transform groundCheck;
    public float groundRadius;
    public LayerMask ground;

    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private bool Ground;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Jump
        if (Input.GetKeyDown(Spacebar) && Ground)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }

        // Move left
        if (Input.GetKey(L))
        {
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
            sr.flipX = true;
        }

        // Move right
        if (Input.GetKey(R))
        {
            rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
            sr.flipX = false;
        }

        // Animator parameters
        anim.SetFloat("speed", Mathf.Abs(rb.velocity.x));
        anim.SetFloat("Height", rb.velocity.y);
        anim.SetBool("Ground", Ground);
    }

    void FixedUpdate()
    {
        if (groundCheck != null)
        {
            Ground = Physics2D.OverlapCircle(
                groundCheck.position,
                groundRadius,
                ground
            );
            return;
        }

        Ground = false;
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider == null)
            return;

        int contactCount = playerCollider.GetContacts(contacts);
        for (int i = 0; i < contactCount; i++)
        {
            if (!contacts[i].collider.isTrigger && contacts[i].normal.y > 0.5f)
            {
                Ground = true;
                break;
            }
        }
    }
}

