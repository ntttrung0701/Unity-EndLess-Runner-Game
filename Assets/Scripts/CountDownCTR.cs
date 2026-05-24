using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CountDownCTR : MonoBehaviour
{
    public static CountDownCTR Instance;
    public int countdownTime;
    public Text countdownTXT;
    public bool isCountingDown = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Giữ cho đối tượng này tồn tại
        }
    }

    public void StartCountdown(int time = 3)
    {
        if (isCountingDown) return; // Nếu đang đếm ngược, không thực hiện gì cả

        countdownTime = time; // Thiết lập thời gian đếm ngược
        countdownTXT.gameObject.SetActive(true); // Hiển thị text countdown
        GameManager.Instance.isCountingDown = true; // Bắt đầu đếm ngược
        StartCoroutine(Countdowntostart());
    }

    IEnumerator Countdowntostart()
    {
        while (countdownTime > 0)
        {
            countdownTXT.text = countdownTime.ToString();
            yield return new WaitForSeconds(1f);
            countdownTime--;
        }

        countdownTXT.text = "Go!";
        yield return new WaitForSeconds(1f);

        countdownTXT.gameObject.SetActive(false);
        GameManager.Instance.isCountingDown = false; // Kết thúc đếm ngược
        GameManager.Instance.StartGame(); // Bắt đầu game sau khi đếm ngược
    }
}