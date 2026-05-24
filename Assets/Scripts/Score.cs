using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public Text scoreTxt; // Hiển thị điểm hiện tại trong trò chơi
    public Text gameOverScoreTxt; // Hiển thị điểm hiện tại trên Game Over panel
    public Text gameOverHighScoreTxt; // Hiển thị điểm cao trên Game Over panel

    private int highScore;

    void Start()
    {
        // Lấy high score từ PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void Update()
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            if (GameManager.Instance.isPlaying) // Chỉ cập nhật điểm khi game đang chơi
            {
                // Sử dụng currentScore từ GameManager và định dạng điểm
                float currentScore = GameManager.Instance.currentScore;
                scoreTxt.text = FormatScoreWithLeadingZeros((int)currentScore); // Hiển thị điểm với định dạng

                // Kiểm tra nếu điểm hiện tại lớn hơn high score
                if (currentScore > highScore)
                {
                    highScore = (int)currentScore;
                    PlayerPrefs.SetInt("HighScore", highScore);
                }
            }
        }
    }

    // Định dạng điểm với số 0 phía trước
    private string FormatScoreWithLeadingZeros(int score)
    {
        string formattedScore = string.Format("{0:D7}", score); // Đảm bảo có đủ 7 chữ số
        return formattedScore.Insert(1, " ").Insert(5, " "); // Thêm khoảng trắng sau chữ số thứ nhất và thứ năm
    }

    // Hiển thị điểm hiện tại và điểm cao trên Game Over panel
    public void DisplayCurrentScoreOnGameOverPanel()
    {
        if (gameOverScoreTxt != null && gameOverHighScoreTxt != null)
        {
            int currentScore = (int)GameManager.Instance.currentScore;
            int highScore = PlayerPrefs.GetInt("HighScore", 0);

            // Hiển thị điểm hiện tại và điểm cao mà không có số 0 phía trước
            gameOverScoreTxt.text = currentScore.ToString();
            gameOverHighScoreTxt.text = highScore.ToString();
        }
        else
        {
            Debug.LogError("GameOverScoreTxt or GameOverHighScoreTxt is not assigned in Score.");
        }
    }
}
