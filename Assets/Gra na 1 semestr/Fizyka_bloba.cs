using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Fizyka_bloba : MonoBehaviour
{
    public float speed = 3f;

    Rigidbody2D rb;
    float jumpHight = 5f;
    public bool grounded;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");

        transform.position = new Vector2(transform.position.x + horizontal * speed * Time.deltaTime, transform.position.y);

        if (grounded == true && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * jumpHight, ForceMode2D.Impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == ("Ground Objects"))
        {
            grounded = true;
        }
    }
}
