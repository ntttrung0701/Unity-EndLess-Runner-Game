using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static Cinemachine.DocumentationSortingAttribute;


public class Health : MonoBehaviour
{
    public static Health instance;
    public int maxHealth;
    private int health;
    private HeartUI heartUI;
    private Rigidbody2D playerRb;
    private Collider2D playerCollider;
    private bool isInvincible = false;
    public bool isRespawning = false; // Thêm biến để kiểm soát trạng thái respawn
    public bool canCollide = true; // Biến để kiểm soát khả năng va chạm

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        playerRb = GameObject.FindGameObjectWithTag("Player").GetComponent<Rigidbody2D>();
        playerCollider = GameObject.FindGameObjectWithTag("Player").GetComponent<Collider2D>();
    }

    public void Start()
    {
        health = maxHealth;
        heartUI = FindObjectOfType<HeartUI>();
        if (heartUI != null)
        {
            heartUI.UpdateHearts(health);
        }

        // Bắt đầu coroutine để kích hoạt canCollide sau 6 giây
        StartCoroutine(ActivateCollisionAfterDelay(6f));
    }

    private IEnumerator ActivateCollisionAfterDelay(float delay)
    {
        canCollide = false; // Ngăn chặn va chạm ngay khi bắt đầu game
        yield return new WaitForSeconds(delay); // Đợi 6 giây
        canCollide = true; // Kích hoạt va chạm sau 6 giây
    }

    public void TakeDamage()
    {
        if (isInvincible || health <= 0 || !canCollide) // Thêm kiểm tra canCollide
        {
            return; // Nếu là bất tử, không làm gì cả
        }

        health -= 1; // Giảm sức khỏe

        if (heartUI != null)
        {
            heartUI.UpdateHearts(health); // Cập nhật UI
        }

        if (health <= 0) // Nếu sức khỏe bằng 0
        {
            GameManager.Instance.GameOver(); // Gọi GameOver
        }
        else
        {
            RespawnPlayer(); // Nếu vẫn còn mạng, respawn
        }
    }

    public void RespawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Camera mainCamera = Camera.main;
            Vector3 cameraPosition = mainCamera.transform.position;
            player.transform.position = new Vector3(cameraPosition.x - 38, cameraPosition.y, player.transform.position.z);
            player.SetActive(true);

            // Kiểm tra trạng thái của CountDownCTR và GameManager
            if (CountDownCTR.Instance != null && !GameManager.Instance.isCountingDown && GameManager.Instance.isPlaying)
            {
                CountDownCTR.Instance.StartCountdown(3); // Đặt thời gian đếm ngược
            }
            else
            {
                Debug.LogError("CountDownCTR.Instance is null or game is already counting down or game is not playing!");
                return; // Thoát sớm nếu có vấn đề
            }

            StartInvincibility(5f); // Bất tử trong 4 giây
            StartCoroutine(RespawnDelay(4f)); // Đợi 4 giây trước khi cho phép nhân vật hành động
        }
        else
        {
            Debug.LogError("Player object not found with tag 'Player'!");
        }
    }
    public void RespawnPlayerIfGameOver()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Camera mainCamera = Camera.main;
            Vector3 cameraPosition = mainCamera.transform.position;
            player.transform.position = new Vector3(cameraPosition.x - 38, cameraPosition.y, player.transform.position.z);
            player.SetActive(true);

            // Kiểm tra trạng thái của CountDownCTR và GameManager
            CountDownCTR.Instance.StartCountdown(3); // Đặt thời gian đếm ngược


            StartInvincibility(5f); // Bất tử trong 4 giây
            StartCoroutine(RespawnDelay(4f)); // Đợi 4 giây trước khi cho phép nhân vật hành động
        }
        else
        {
            Debug.LogError("Player object not found with tag 'Player'!");
        }
    }
    public void RespawnPlayerIfCollideBorder()
    {
        if (health == 0) // Kiểm tra nếu không còn mạng
        {
            GameManager.Instance.GameOver(); // Gọi GameOver
            return; // Kết thúc hàm nếu đã game over
        }
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Camera mainCamera = Camera.main;
            Vector3 cameraPosition = mainCamera.transform.position;
            player.transform.position = new Vector3(cameraPosition.x - 38, cameraPosition.y, player.transform.position.z);
            player.SetActive(true);

            if (!GameManager.Instance.isCountingDown) // Chỉ bắt đầu đếm ngược nếu chưa có đếm ngược nào đang diễn ra
            {
                CountDownCTR.Instance.StartCountdown(3); // Đặt thời gian đếm ngược
            }

            StartInvincibility(5f); // Bất tử trong 4 giây
            StartCoroutine(RespawnDelay(4f)); // Đợi 4 giây trước khi cho phép nhân vật hành động
        }

        else
        {
            Debug.LogError("Player object not found with tag 'Player'!");
        }
    }
    private IEnumerator RespawnDelay(float delay)
    {
        isRespawning = true;
        canCollide = false; // Ngăn chặn va chạm
        playerRb.gravityScale = 0; // Vô hiệu hóa trọng lực
        playerCollider.enabled = false; // Vô hiệu hóa va chạm

        // Đợi cho đếm ngược hoàn thành
        yield return new WaitForSeconds(delay); // Đợi thời gian đếm ngược

        playerRb.gravityScale = 1; // Khôi phục trọng lực
        playerCollider.enabled = true; // Khôi phục va chạm
        isRespawning = false; // Kết thúc trạng thái respawn
        canCollide = true; // Cho phép va chạm sau khi respawn hoàn tất
    }

    private void Update()
    {
        if (isRespawning)
        {
            // Nếu đang respawn, không cho phép nhân vật di chuyển
            playerRb.linearVelocity = Vector2.zero; // Đặt vận tốc về 0
        }
    }

    public void StartInvincibility(float duration)
    {
        isInvincible = true;
        playerRb.gravityScale = 0; // Vô hiệu hóa trọng lực
        playerCollider.enabled = false; // Vô hiệu hóa va chạm
        Invoke("EndInvincibility", duration);
    }
    public void Heal()
    {
        if (health < maxHealth) // Kiểm tra nếu sức khỏe chưa đạt tối đa
        {
            health += 1; // Tăng sức khỏe lên 1
            if (heartUI != null)
            {
                heartUI.UpdateHearts(health); // Cập nhật UI
            }
        }
    }
    public void EndInvincibility()
    {
        isInvincible = false;
        // Không khôi phục va chạm tại đây vì đã khôi phục trong RespawnDelay
    }

}