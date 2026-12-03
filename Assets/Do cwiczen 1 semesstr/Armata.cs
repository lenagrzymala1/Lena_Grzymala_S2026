using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata : MonoBehaviour
{
    public GameObject pociskRef;
    public Transform shootPoint;


    public float force = 10;

    public float rotateSpeed = -5;

    // Update is called once per frame
    void Update()
    {
        //obracanie
        transform.Rotate(0, 0, rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));


        //strzelanie
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject spawned = Instantiate(pociskRef, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(transform.up * force, ForceMode2D.Impulse);
        }

    }
}
