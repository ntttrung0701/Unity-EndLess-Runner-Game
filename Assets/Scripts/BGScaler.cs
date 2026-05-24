using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGScaler : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Vector3 tempScale = transform.localScale;

        float width = sr.bounds.size.x;
        float height = sr.bounds.size.y;


        float BgHeight = Camera.main.orthographicSize * 2f;
        float BgWidth = BgHeight * Screen.width/Screen.height;

        tempScale.y = BgHeight / height;
        tempScale.x = BgWidth / width;
        transform.localScale = tempScale;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
