using UnityEngine;

public class DownBorderCollide : MonoBehaviour
{
    private GameObject player;
    public GameObject explosionPrefab;

    private void Awake()
    {
        // Tìm đối tượng Player dựa vào tag
        player = GameObject.FindGameObjectWithTag("Player");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra va chạm với Player
        if (collision.CompareTag("Player") && GameManager.Instance.isPlaying)
        {
            // Tạo vụ nổ tại vị trí của Player
            GameObject explosion = Instantiate(explosionPrefab, player.transform.position, Quaternion.identity);
            explosion.tag = "SpawnedObject";

            // Phát âm thanh chết
            Controller controller = player.GetComponent<Controller>();
            if (controller != null)
            {
                controller.PlayDeathSound();
            }

            // Kiểm tra và tắt khiên, nếu nó đang hoạt động
            if (ShieldActive.instance != null && ShieldActive.instance.shieldObject.activeSelf)
            {
                ShieldActive.instance.shieldObject.SetActive(false);
            }

            // Gây sát thương và xử lý mạng
            Health.instance.TakeDamage(); // Gọi hàm này để xử lý sát thương
            Health.instance.RespawnPlayerIfCollideBorder(); // Respawn nhân vật khi va chạm với border

            // Không cần gọi ClearSpawnedObjects() tại đây
        }
    }
}