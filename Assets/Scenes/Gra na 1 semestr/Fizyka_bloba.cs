using UnityEngine;

public class Fizyka_bloba : MonoBehaviour
{
    public float speed = 4.5f;
    public float jumpHeight = 6.5f;
    public float airRotationSpeed = 12f;

    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private bool grounded;
    [SerializeField] private Animator animator;
    private bool isGravityFlipped = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;
        isGravityFlipped = false;
        Physics2D.gravity = new Vector2(0f, -9.81f);
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");


        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

        if (horizontal > 0.01f)
        {
            sprite.flipX = false;
        }
        else if (horizontal < -0.01f)
        {
            sprite.flipX = true;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            isGravityFlipped = !isGravityFlipped;
            Vector2 scale = transform.localScale;
            scale.y = Mathf.Abs(scale.y) * (isGravityFlipped ? -1f : 1f);
            transform.localScale = scale;

            grounded = false;
        }

        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            float jumpDirection = -Mathf.Sign(Physics2D.gravity.y);
            rb.AddForce(Vector2.up * jumpDirection * jumpHeight, ForceMode2D.Impulse);
        }

        animator.SetBool("isRunning", Mathf.Abs(horizontal) > 0.01f && grounded);
        animator.SetBool("isJumping", !grounded);

       

    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = false;
        }
    }
}
