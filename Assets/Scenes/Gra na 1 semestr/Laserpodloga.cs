using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Laserpodloga : MonoBehaviour
{

    bool touch;

    void Update()
    {
        if(touch == true)
        {
            SceneManager.LoadScene("DeathScreen");
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Laser"))
        {
            touch = true;
        }
    }
}
