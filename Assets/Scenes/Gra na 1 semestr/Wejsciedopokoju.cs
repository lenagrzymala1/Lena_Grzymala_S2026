using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wejsciedopokoju : MonoBehaviour
{
    public float odlegloscdoprzejscia = 0.1f;
    public float predkoscwejscia = 1f;
    public MonoBehaviour skryptRuchu;
    public string nazwabiegu = "isRunning";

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
            anim.SetBool(nazwabiegu, true);
        }
    }


    
    void Update()
    {
        if (!czywchodzi) return;

        transform.position = Vector3.MoveTowards(transform.position, celpozycji, predkoscwejscia * Time.deltaTime);

        if (Vector3.Distance(transform.position, celpozycji) <= 0.05f)
        {
            transform.position = celpozycji;
            czywchodzi = false;

            if (anim != null)
            {
                anim.SetBool(nazwabiegu, false);
            }

            if (rb != null)
            {
                rb.isKinematic = false;
            }

            if (skryptRuchu != null)
            {
                skryptRuchu.enabled = true;
            }
        }
    }
}
