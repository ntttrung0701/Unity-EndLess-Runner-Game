using System.Collections;
using UnityEngine;

public class ShieldActive : MonoBehaviour
{
    public static ShieldActive instance; // Biến singleton để truy cập từ nơi khác
    public GameObject shieldObject; // GameObject có tên "Shield" để hiển thị
    private float shieldDuration = 15f; // Thời gian khiên hoạt động

    private void Awake()
    {
        // Đảm bảo rằng chỉ có một instance của ShieldActive
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ActivateShield()
    {
        if (shieldObject != null) // Kiểm tra nếu shieldObject tồn tại
        {
            shieldObject.SetActive(true); // Kích hoạt GameObject Shield

            if (Health.instance != null) // Kiểm tra nếu Health.instance tồn tại
            {
                Health.instance.StartInvincibility(shieldDuration); // Kích hoạt cơ chế bất tử cho Player
            }
            else
            {
                Debug.LogError("Health.instance is null. Please ensure there is a Health component in the scene.");
            }

            StartCoroutine(DeactivateShieldAfterTime(shieldDuration)); // Đếm ngược thời gian khiên
        }
        else
        {
            Debug.LogError("Shield object is null. Please check if it has been assigned correctly.");
        }
    }

    private IEnumerator DeactivateShieldAfterTime(float duration)
    {
        yield return new WaitForSeconds(duration); // Đợi trong thời gian khiên hoạt động
        shieldObject.SetActive(false); // Tắt GameObject Shield
        Health.instance.EndInvincibility(); // Kết thúc cơ chế bất tử khi khiên tắt
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra va chạm với DownBorder
        if (collision.CompareTag("DownBorder"))
        {
            // Nếu có va chạm với DownBorder, tắt khiên và bỏ cơ chế bất tử
            shieldObject.SetActive(false); // Tắt khiên
            Health.instance.EndInvincibility(); // Kết thúc cơ chế bất tử
        }
    }
}