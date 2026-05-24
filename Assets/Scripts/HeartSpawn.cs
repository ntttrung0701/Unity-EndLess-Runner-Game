using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartSpawn : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && Health.instance.canCollide) // Kiểm tra nếu va chạm với nhân vật
        {
            Health playerHealth = other.GetComponent<Health>(); // Lấy thành phần Health của nhân vật
            if (playerHealth != null)
            {
                playerHealth.Heal(); // Gọi phương thức Heal
            }
            Destroy(gameObject); // Xóa đối tượng trái tim sau khi va chạm
        }
        else if (other.CompareTag("Border"))
        {
            Destroy(gameObject); // Xóa trái tim nếu va chạm với biên
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {

    }
}
