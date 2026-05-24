using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform cameraTranform;
    public Vector3 offset;

    // Start is called before the first frame update
    void Start()
    {
        if(cameraTranform == null)
        {
            cameraTranform = Camera.main.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = cameraTranform.position + offset;
    }
}
