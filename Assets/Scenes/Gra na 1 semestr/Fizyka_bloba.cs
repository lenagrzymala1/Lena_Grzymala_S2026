using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Fizyka_bloba : MonoBehaviour
{
    public float speed = 2.8f;
    SpriteRenderer sprite;
    Rigidbody2D rb;
    float jumpHight = 5.2f;
    bool grounded;
    [SerializeField] private Animator animator;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");

        transform.position = new Vector2(transform.position.x + horizontal * speed * Time.deltaTime, transform.position.y);

        if (horizontal > 0.01f)
        {
            sprite.flipX = false;
        }
        else if (horizontal < -0.01f)
        {
            sprite.flipX = true;
        }

        if (horizontal != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        if (grounded == true && Input.GetKeyDown(KeyCode.Space))
        {
            float jumpDirection = -Mathf.Sign(Physics2D.gravity.y);
            animator.SetBool("isJumping", true);
            rb.AddForce(Vector2.up * jumpDirection * jumpHight, ForceMode2D.Impulse);
        }
        else
        {
            animator.SetBool("isJumping", false);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = true;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = false;
        }
    }
}
