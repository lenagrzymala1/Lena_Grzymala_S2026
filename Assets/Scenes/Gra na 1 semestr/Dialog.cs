using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dialog : MonoBehaviour
{
    public Rigidbody2D rb;
    public GameObject paneldialogu;
    public MonoBehaviour skryptruchu;
    private bool czydialogtrwa = false;
    private bool czyjuzbyl = false;


    void Start()
    {
        if (paneldialogu != null)
        {
            paneldialogu.SetActive(false);
        }
    }


    void Update()
    {
        if (czydialogtrwa && Input.GetKeyDown(KeyCode.Space))
        {
            ZakonczDialog();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") && !czyjuzbyl)
        {
            RozpocznijDialog(collision.gameObject);
        }
    }

    private void RozpocznijDialog(GameObject gracz)
    {
        czydialogtrwa = true;
        czyjuzbyl = true;

        if (paneldialogu != null)
        {
            paneldialogu.SetActive(true);
        }

        if (skryptruchu != null)
        {
            skryptruchu.enabled = false;
        }

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        Animator anim = gracz.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetBool("isRunning", false);
        }
    }

    private void ZakonczDialog()
    {
        czydialogtrwa = false;

        if (paneldialogu != null)
            paneldialogu.SetActive(false);

        if (skryptruchu != null)
            skryptruchu.enabled = true;
    }

}
