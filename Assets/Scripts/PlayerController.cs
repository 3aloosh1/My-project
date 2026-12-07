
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

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (Time.timeScale <= 0) return;
        bool managed = Bloomfall.Navigation.MenuNavigation.ManagesGameplay;
        // Jump
        if ((Input.GetKeyDown(Spacebar) || (managed && Input.GetKeyDown(KeyCode.Space))) && Ground)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }

        // Move left
        if (Input.GetKey(L) || (managed && Input.GetKey(KeyCode.LeftArrow)))
        {
            rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
            sr.flipX = true;
        }

        // Move right
        if (Input.GetKey(R) || (managed && Input.GetKey(KeyCode.RightArrow)))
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
        Ground = Physics2D.OverlapCircle(
            groundCheck.position,
            groundRadius,
            ground
        );
    }
}

