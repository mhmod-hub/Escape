using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameTimer : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] float totalTime = 300f; // بالثواني، 300 = 5 دقايق
    [SerializeField] TMP_Text timerText;

    [Header("Game Over")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] string mainMenuSceneName = "MainMenu";

    float timeLeft;
    bool running;

    void Start()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        timeLeft = totalTime;
        running = true;
        gameOverPanel.SetActive(false);
        UpdateText();
    }

    void Update()
    {
        if (!running) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            UpdateText();
            Lose();
            return;
        }
        UpdateText();
    }

    void UpdateText()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    void Lose()
    {
        running = false;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;               // يوقف اللعبة
        Cursor.lockState = CursorLockMode.None; // عشان تقدر تدوس على الزرار
        Cursor.visible = true;
        AudioListener.pause = true;
    }

    // لما اللاعب يهرب، استدعيها من أي سكريبت: FindFirstObjectByType<GameTimer>().StopTimer();
    public void StopTimer()
    {
        running = false;
    }

    public void RestartGame()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}