using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public GameObject GameOverPanel;

    // Kích hoạt màn hình Game Over khi được gọi từ GameManager
    public void ActivateGameOver()
    {
        GameOverPanel.SetActive(true);
    }

    // Khởi động lại màn chơi hiện tại
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
