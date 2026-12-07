using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinBoxScript : MonoBehaviour
{

    bool touch;

    void Update()
    {
        if (touch == true)
        {
            SceneManager.LoadScene("WinScreen");
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Win"))
        {
            touch = true;
        }
    }
}
