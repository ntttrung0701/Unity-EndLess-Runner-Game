using UnityEngine;
using TMPro;
using System;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;
    [SerializeField] private GameObject startMenuUI;
    [SerializeField] private GameObject gameOverUI;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] public CountDownCTR countdownController;
    [SerializeField] private Score scoreScript; // Đảm bảo đã gán đối tượng Score

    private GameManager gamem;

    private void Start()
    {
        gamem = GameManager.Instance;
        gamem.onGameOver.AddListener(ActivateGameOverUI);
    }

    // Xử lý khi nhấn nút Play từ StartMenu
    public void PlayButtonHardler()
    {
        startMenuUI.SetActive(false);  // Ẩn menu khởi động
        countdownController.StartCountdown();  // Bắt đầu đếm ngược
    }

    // Xử lý khi game over
    public void ActivateGameOverUI()
    {
        if (scoreScript != null)
        {
            scoreScript.DisplayCurrentScoreOnGameOverPanel(); // Hiển thị điểm hiện tại và điểm cao trên Game Over panel
        }
        else
        {
            Debug.LogError("Score script is not assigned in UiManager.");
        }

        gameOverUI.SetActive(true);  // Hiện panel GameOver
    }

    // Xử lý khi nhấn nút Replay trong màn hình gameover
    public void ReplayButtonHandler()
    {
        HideGameOverPanel();
        GameManager.Instance.RestartGameOver();
    }

    public void ReplayButtonPause()
    {
        HidePausePanel();
        GameManager.Instance.RestartGamePause();
    }

    public void ShowCountdown()
    {
        countdownController.enabled = true;
        CountDownCTR.Instance.StartCountdown();
        Health.instance.RespawnPlayer(); // Respawn the player at the correct time
    }
    public void HideGameOverPanel()
    {
        gameOverUI.SetActive(false); // Ẩn GameOver panel khi bắt đầu lại
    }
    public void HideStartMenu()
    {
        startMenuUI.SetActive(false);
    }
    public void ActiveStartMenu()
    {
        startMenuUI.SetActive(true);
    }
    public void HidePausePanel()
    {
        pauseUI.SetActive(false);
    }
}
