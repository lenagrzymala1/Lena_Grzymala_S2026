using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Skok_bloba : MonoBehaviour
{
    Rigidbody2D rb;
    public float jump = 5f;

    public LayerMask whatIsGround;
    public float groundCheckDistance = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (TouchesGround())
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.AddForce(transform.up * jump);
            }
        }
    }
    public bool TouchesGround()
    {
        return Physics2D.Raycast(transform.position, -transform.up, groundCheckDistance, whatIsGround);
    }
}
