using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zmiana_grawitacji : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Physics2D.gravity = -Physics2D.gravity;
        }
    }
}
