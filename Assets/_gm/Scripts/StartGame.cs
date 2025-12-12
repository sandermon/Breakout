using TMPro;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private GamePlayManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnStartButtonClicked()
    {
        EventManager.GameStarted?.Invoke();


        string playerName = nameInputField.text;

        if (string.IsNullOrWhiteSpace(playerName))
        {
            playerName = "player";
        }
        if (playerName != null)
        {
            playerNameText.text = playerName;
        }

        if (gameManager != null)
        {
            gameManager.OnGameStarted();
        }

        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
        }
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }
    
    public void OnReplayButtonClicked()
    {
        EventManager.GameStarted?.Invoke();
        // ابتدا توپ و پدل را فعال و ریست می‌کنیم
        if (gameManager != null)
        {
            gameManager.ball.gameObject.SetActive(true);
            gameManager.ball.ResettBall();
            gameManager.Paddel.ResetPaddle();
            gameManager.Paddel.gameObject.SetActive(true);

            // شروع بازی
            gameManager.OnGameStarted();
        }

        // حالا پنل‌ها را مدیریت می‌کنیم
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (gameManager.victoryPanel != null)
            gameManager.victoryPanel.SetActive(false);

        if (gamePanel != null)
            gamePanel.SetActive(true);
    }


}
