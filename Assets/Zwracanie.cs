using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class Zwracanie : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Fib: " + ReturnFibo());
        Debug.Log("Current pos: " + GetPos());
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public Vector3 GetPos()
    {
        return transform.position;
    } 


    public int ReturnFibo()
    {
        int ret = 1;
        int lastNum = 1;

        for(int i = 0; i <10; i++)
        {
            lastNum = ret;
            lastNum = ret - lastNum;
        }
        return ret;
    }
}
