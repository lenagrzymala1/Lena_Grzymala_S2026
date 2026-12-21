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
    private float horizontal;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        rb.freezeRotation = true;
        isGravityFlipped = false;
        Physics2D.gravity = new Vector2(0f, -9.81f);
    }

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (horizontal > 0.01f) sprite.flipX = false;
        else if (horizontal < -0.01f) sprite.flipX = true;

        if (Input.GetKeyDown(KeyCode.F))
        {
            isGravityFlipped = !isGravityFlipped;
            Physics2D.gravity = new Vector2(0f, isGravityFlipped ? 9.81f : -9.81f);

            Vector2 scale = transform.localScale;
            scale.y = Mathf.Abs(scale.y) * (isGravityFlipped ? -1f : 1f);
            transform.localScale = scale;

            grounded = false;
        }

        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            float jumpDirection = -Mathf.Sign(Physics2D.gravity.y);
            rb.velocity = new Vector2(rb.velocity.x, jumpDirection * jumpHeight);
            grounded = false;
        }

        animator.SetBool("isRunning", Mathf.Abs(horizontal) > 0.01f && grounded);
        animator.SetBool("isJumping", !grounded);
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground Objects"))
        {
            grounded = false;
        }
    }
}