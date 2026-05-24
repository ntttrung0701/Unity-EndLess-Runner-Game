using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneShoot : MonoBehaviour
{
    public GameObject laserPrefab; // Prefab laser
    private GameObject laserInstance; // Instance của laser

    private void Start()
    {
        // Tạo laser nhưng không kích hoạt (ẩn)
        laserInstance = Instantiate(laserPrefab, transform.position, Quaternion.identity);
        laserInstance.SetActive(false); // Ẩn laser ngay từ đầu
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Border")
        {
            Destroy(this.gameObject);
        }
        if (collision.CompareTag("Laser")) // Kiểm tra va chạm với border
        {
            ActivateLaser(); // Kích hoạt laser
        }
    }

    private void ActivateLaser()
    {
        // Đặt vị trí của laser ở (-39, -1, 0) so với vị trí của máy bay
        Vector3 laserPosition = transform.position + new Vector3(-39f, -1f, 0f);
        laserInstance.transform.position = laserPosition; // Cập nhật vị trí laser
        laserInstance.SetActive(true); // Kích hoạt laser

        // Nếu cần, thêm logic cho laser để nó di chuyển hoặc hoạt động
    }
}