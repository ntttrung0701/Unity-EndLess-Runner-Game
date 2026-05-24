using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldCollide : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.tag == "Border")
        {
            Destroy(this.gameObject);
        }

        if (collider.CompareTag("Player")) // Kiểm tra va chạm với Player
        {
            ShieldActive.instance.ActivateShield(); // Kích hoạt khiên cho Player
            Destroy(gameObject); // Xóa Prefab khiên sau khi va chạm
        }
    }
}