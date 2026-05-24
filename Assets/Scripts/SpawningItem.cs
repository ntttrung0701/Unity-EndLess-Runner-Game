using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawningItem : MonoBehaviour
{
    public GameObject objectacle; // Đối tượng muốn spawn
    public float MaxX;
    public float MinX;
    public float MaxY;
    public float MinY;
    public float TimingSpawnBetween; // Thời gian giữa các lần spawn

    private void Start()
    {
        // Bắt đầu Coroutine để spawn sau khoảng thời gian
        StartCoroutine(SpawnObjects());
    }

    private IEnumerator SpawnObjects()
    {
        // Đợi một khoảng thời gian trước khi bắt đầu spawn
        yield return new WaitForSeconds(TimingSpawnBetween);

        while (GameManager.Instance.isPlaying && Health.instance.canCollide)
        {
            SpawnRandom();
            yield return new WaitForSeconds(TimingSpawnBetween); // Đợi thêm thời gian trước khi spawn lần tiếp theo
        }
    }

    void SpawnRandom()
    {
        float X = Random.Range(MinX, MaxX);
        float Y = Random.Range(MinY, MaxY);

        Instantiate(objectacle, transform.position + new Vector3(X, Y, 0), transform.rotation);
    }
}
