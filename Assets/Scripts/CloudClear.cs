using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudClear : MonoBehaviour
{
    
    private void OnTriggerEnter2D(Collider2D Border)
    {
        if (Border.tag == "Border")
        {
            Destroy(this.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

    }
}
