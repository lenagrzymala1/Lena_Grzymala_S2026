using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class Jumper : MonoBehaviour
{
    //This class requires RigidBody2D
    //The purpose of this class is to automatically
    //perform a jump the moment the object touches
    //the ground with random height in set range 

    public Rigidbody2D rb;

    public float maxJump = 5f;
    public float minJump = 1f;

    public LayerMask whatIsGround;
    public float groundCheckDistance = 1f;


    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (TouchesGround())
        {
            DoRandomJump();
        }
    }

    //Return if ground is under object
    public bool TouchesGround()
    {
        return Physics2D.Raycast(transform.position, -transform.up, groundCheckDistance, whatIsGround);
    }

    public void DoRandomJump()
    {
        float jumpForce = Random.Range(maxJump, minJump);
    }


}
