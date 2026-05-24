using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spawning : MonoBehaviour
{
    public GameObject objectacle;
    public float MaxX;
    public float MinX;
    public float MaxY;
    public float MinY;
    public float TimingSpawnBetween;
    private float TimeSpawn;


    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.isPlaying && Health.instance.canCollide) // Thêm kiểm tra canCollide
        {
            if (Time.time > TimeSpawn)
            {
                SpawnRandom();
                TimeSpawn = Time.time + TimingSpawnBetween;
            }
        }
    }

    void SpawnRandom()
    {
        float X = Random.Range(MinX, MaxY);
        float Y = Random.Range(MinY, MaxY);

        Instantiate(objectacle, transform.position + new Vector3(X, Y, 0), transform.rotation);
    }
}
