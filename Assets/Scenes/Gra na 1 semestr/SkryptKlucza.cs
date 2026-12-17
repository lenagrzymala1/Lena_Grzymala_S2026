using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkryptKlucza : MonoBehaviour
{
    public GameObject blokusun;
    public Material materialpo;
    public float ileobizyc = 0.15f;

    private SpriteRenderer sprite;
    private Material materialprzed;
    private Vector2 pozycjapocz;
    private bool aktywowany = false;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        pozycjapocz = transform.position;

        if (sprite != null)
        {
            materialprzed = sprite.material;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Odblokujprzejscie();
        }
    }

    private void Odblokujprzejscie()
    {
        if (aktywowany) return;
        aktywowany = true;

        if (blokusun != null)
        {
            blokusun.SetActive(false);
        }

        if (sprite != null && materialpo != null)
        {
            sprite.material = materialpo;
        }
        transform.position = new Vector2(transform.position.x, transform.position.y - ileobizyc);
    }

    private void ResetujPrzycisk()
    {
        aktywowany = false;
        transform.position = pozycjapocz;

        if(sprite != null && materialprzed != null)
        {
            sprite.material = materialprzed;
        }
        
        if (blokusun != null)
        {
            blokusun.SetActive(true);
        }
    }

    void Update()
    {
        
    }
}
