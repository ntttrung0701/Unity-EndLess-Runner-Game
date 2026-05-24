using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    // Start is called before the first frame update
    public float lifetime = 4f; // Thời gian tồn tại của laser

    private void Start()
    {
        // Hủy laser sau một khoảng thời gian
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) // Kiểm tra va chạm với người chơi
        {
            // Gọi hàm mất mạng ở đây
            Health.instance.TakeDamage(); // Hoặc bất kỳ phương thức nào bạn dùng để xử lý mất máu
            Destroy(gameObject); // Hủy laser
        }
    }
}
