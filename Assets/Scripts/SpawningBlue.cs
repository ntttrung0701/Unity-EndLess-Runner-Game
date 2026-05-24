using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawningBlue : MonoBehaviour
{
    public GameObject objectacle;
    public float MaxX;
    public float MinX;
    public float MaxY;
    public float MinY;
    public float TimingSpawnBetween;
    private float TimeSpawn;

    void Update()
    {
        if (GameManager.Instance.isPlaying && Health.instance.canCollide && GameManager.Instance.currentScore >= 1500f)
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
        float X = Random.Range(MinX, MaxX);
        float Y = Random.Range(MinY, MaxY);

        Instantiate(objectacle, transform.position + new Vector3(X, Y, 0), transform.rotation);
    }
}