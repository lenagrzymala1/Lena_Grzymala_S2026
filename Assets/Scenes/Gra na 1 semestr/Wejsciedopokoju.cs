using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wejsciedopokoju : MonoBehaviour
{
    public float odlegloscdoprzejscia = 2.5f;
    public float predkoscwejscia = 3f;
    public MonoBehaviour skryptRuchu;
    public string nazwabiegu = "speed";

    private Animator anim;
    private Rigidbody2D rb;
    private Vector3 celpozycji;
    private bool czywchodzi = true;


    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        celpozycji = transform.position + new Vector3(odlegloscdoprzejscia, 0);

        if (skryptRuchu != null)
        {
            skryptRuchu.enabled = false;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;
        }

        if (anim != null)
        {
            anim.SetFloat(nazwabiegu, 1f);
        }

    }


    
    void Update()
    {
        
    }
}
