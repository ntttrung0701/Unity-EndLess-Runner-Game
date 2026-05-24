using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallex : MonoBehaviour
{
    public float animationSpeed;
    public Renderer BackgroundRenderer;

    void Update()
    {
        BackgroundRenderer.material.mainTextureOffset += new Vector2(animationSpeed * Time.deltaTime, 0f);
    }
}
