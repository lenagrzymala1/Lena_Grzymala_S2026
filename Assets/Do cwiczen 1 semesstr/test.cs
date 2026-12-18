using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class test : MonoBehaviour
{
    public SpriteRenderer sprite;
    float speed = 4f;

    void Start()
    {

    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        transform.position = new Vector2(transform.position.x + horizontal * speed * Time.deltaTime, transform.position.y);
        transform.position = new Vector2(transform.position.x, transform.position.y + vertical * speed * Time.deltaTime);
    }
}