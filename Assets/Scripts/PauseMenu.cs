using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] public GameObject pauseMenu;
    [SerializeField] public GameObject startMenu; // Thêm biến cho StartMenu Panel

    private bool isPaused = false; // Biến để theo dõi trạng thái pause

    private void Update()
    {
        // Kiểm tra xem phím ESC có được nhấn hay không
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume(); // Nếu đang pause, gọi Resume
            }
            else
            {
                Pause(); // Nếu không đang pause, gọi Pause
            }
        }
    }

    public void Pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true; // Đặt trạng thái là paused
    }

    public void Resume()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false; // Đặt trạng thái là không paused
    }

    public void Home()
    {
        // Ẩn pauseMenu và game UI, hiển thị StartMenu
        pauseMenu.SetActive(false);

        // Đặt lại thời gian
        Time.timeScale = 1f;

        // Gọi hàm ClearToHome trong GameManager để reset trạng thái game
        GameManager.Instance.ClearToHome();

        // Hiển thị StartMenu
        startMenu.SetActive(true);
    }

    public void Replay()
    {
        Time.timeScale = 1f;  // Đảm bảo thời gian được thiết lập lại bình thường
        GameManager.Instance.RestartGamePause();  // Gọi hàm restart trong GameManager để bắt đầu lại game
    }
}