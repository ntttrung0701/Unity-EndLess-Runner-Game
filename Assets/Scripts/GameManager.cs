using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float currentScore = 0f;
    public bool isPlaying = false;
    public bool isCountingDown = false;

    public UnityEvent onPlay = new UnityEvent();
    public UnityEvent onGameOver = new UnityEvent();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    private void Update()
    {
        if (isPlaying && !Health.instance.isRespawning) // Kiểm tra nếu không đang respawn và đang chơi
        {
            currentScore += Time.deltaTime * 10f;
        }
    }

    public void StartGame()
    {
        isPlaying = true; // Start playing
        isCountingDown = false; // End countdown
        onPlay.Invoke(); // Invoke start game event
    }



    public void GameOver()
    {
        isPlaying = false; // Ngăn không cho trò chơi tiếp tục
        isCountingDown = false; // Ngăn không cho đếm ngược khi game over
        onGameOver.Invoke(); // Trigger game over event
        ClearSpawnedObjects();
        GameObject gameOverPanel = GameObject.Find("GameOverPanel");
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Hiện panel Game Over
        }
        ClearSpawnedObjects();
    }

    public void RestartGameOver()
    {
        currentScore = 0f;
        CameraMovement cameraMovement = FindObjectOfType<CameraMovement>();
        cameraMovement.ResetCameraPosition();
        
        ClearSpawnedObjects(); // Xóa tất cả các đối tượng trước khi khởi động lại
        
        Health.instance.RespawnPlayerIfGameOver();
        Health.instance.Start();
        GameObject gameOverPanel = GameObject.Find("GameOverPanel");
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    public void RestartGamePause()
    {
        currentScore = 0f;
        CameraMovement cameraMovement = FindObjectOfType<CameraMovement>();
        cameraMovement.ResetCameraPosition();

        ClearSpawnedObjects();
        Health.instance.RespawnPlayerIfGameOver();
        Health.instance.Start();
        
        GameObject Restartpause = GameObject.Find("PauseMenu");
        if (Restartpause != null)
        {
            Restartpause.SetActive(false);
        }

        
    }
    public void QuitgameOver()
    {
        currentScore = 0f;
        // Hide GameOver panel
        ClearSpawnedObjects();
        Health.instance.RespawnPlayerIfGameOver();
        Health.instance.Start();
        
        CameraMovement cameraMovement = FindObjectOfType<CameraMovement>();
        cameraMovement.ResetCameraPosition();

        isPlaying = false;
    }
    public void ClearToHome()
    {
        // Reset điểm số về 0
        currentScore = 0f;

        // Xóa tất cả các đối tượng đã sinh ra
        ClearSpawnedObjects();

        // Đặt lại trạng thái của sức khỏe nhân vật
        Health.instance.RespawnPlayerIfGameOver();

        // Khởi động lại sức khỏe
        Health.instance.Start();

        // Đặt lại vị trí camera về vị trí ban đầu
        CameraMovement cameraMovement = FindObjectOfType<CameraMovement>();
        if (cameraMovement != null)
        {
            cameraMovement.ResetCameraPosition();
        }

        // Dừng game
        isPlaying = false; // Ngăn không cho trò chơi tiếp tục
    }
    public void HomeAtGameOver()
    {
        // Ẩn pauseMenu và game UI, hiển thị StartMenu
        UiManager.Instance.HideGameOverPanel();

        // Đặt lại thời gian
        Time.timeScale = 1f;

        // Nếu cần, reset trạng thái game tại đây
        UiManager.Instance.ActiveStartMenu();
        ClearToHome();

    }
    public void ClearSpawnedObjects()
    {
        // Xóa tất cả các đối tượng có tag "PlaneCollide"
        GameObject[] spawnedObjects = GameObject.FindGameObjectsWithTag("PlaneCollide");
        foreach (GameObject obj in spawnedObjects)
        {
            Destroy(obj);
        }

        // Xóa tất cả các đối tượng có tag "Heart"
        GameObject[] heartObjects = GameObject.FindGameObjectsWithTag("Heart");
        foreach (GameObject heart in heartObjects)
        {
            Destroy(heart);
        }

        // Xóa tất cả các đối tượng có tag "Shield"
        GameObject[] shieldObjects = GameObject.FindGameObjectsWithTag("Shield");
        foreach (GameObject shield in shieldObjects)
        {
            Destroy(shield);
        }
        GameObject[] exploObject = GameObject.FindGameObjectsWithTag("Explosion");
        foreach (GameObject explosiion in exploObject)
        {
            Destroy(explosiion);
        }
        // Nếu có bất kỳ tag nào khác mà bạn muốn xóa, bạn có thể thêm vào đây
    }
    public void Exit()
    {
        Application.Quit();
    }
}
