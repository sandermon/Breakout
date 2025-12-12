using System.Security.Cryptography.X509Certificates;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayManager : MonoBehaviour
{
    int score;
    public int health = 3;
    public GameObject[] heart;
    public GnarBricks brickSpawner;
    public TMP_Text playerScoreText;
    public Ball ball;
    public HandlerPaddel Paddel;
    public bool gameStarted = false;
    public GameObject menuPanel;
    public GameObject victoryPanel;

    public GameObject gamePanel;
    public GnarBricks gnarBricks;

    public AudioSource audioSource;
    public AudioSource victorySource;

    public Transform headTransform;
    public float headAmplitude = 10f;
    public float headSpeed = 20f;
    private Vector2 headStartPos;

    private int totalBricks;

    // public Image victoryImage;
    public GameObject victoryImage;
    public GameObject playImage;


    void Start()
    {
        //game has not started
        gameStarted = false;
        brickSpawner.gameObject.SetActive(false);

        ball.gameObject.SetActive(false);
        Paddel.gameObject.SetActive(false);
        victoryPanel.SetActive(false);

        if (headTransform != null)
        {
            headStartPos = headTransform.localPosition;
        }
    }

    void Update()
    {
        if (gameStarted && audioSource.isPlaying && headTransform != null)
        {
            // حرکت بالا و پایین سر
            float offset = Mathf.Sin(Time.time * headSpeed) * headAmplitude;
            headTransform.localPosition = headStartPos + Vector2.up * offset;
        }
    }


    void OnEnable()
    {
        EventManager.OnBrickDestroyed += Score;
        EventManager.OutBall += BallIsOut;
        EventManager.GameStarted += OnGameStarted;

    }

    void OnDisable()
    {
        EventManager.OnBrickDestroyed -= Score;
        EventManager.OutBall -= BallIsOut;
        EventManager.GameStarted -= OnGameStarted;
    }


    //Player Score management
    void Score(Brick b)
    {
        score++;
        playerScoreText.text = score.ToString();

        if (score >= totalBricks)
        {
            Victory();
        }
    }

    public void OnGameStarted()
    {
        totalBricks = gnarBricks.TotalBricks;

        gameStarted = true;
        audioSource.Play();
       
        brickSpawner.CreateBricks();
        brickSpawner.gameObject.SetActive(true);

        playImage.SetActive(true);
        headTransform.gameObject.SetActive(true);
        victoryImage.gameObject.SetActive(false);

        ball.ResettBall();
        Paddel.ResetPaddle();
        ball.gameObject.SetActive(true);
        Paddel.gameObject.SetActive(true);

        score = 0;
        score = 0;
        playerScoreText.text = score.ToString();
        health = 3;
        for (int i = 0; i < heart.Length; i++)
        {
            heart[i].SetActive(true);
        }
    }


    //ٌwhen Ball is out
    void BallIsOut(bool isOut)
    {
        // health managemant
        if (isOut && health > 0)
        {
            health--;
            heart[health].SetActive(false);
        }

        if (health <= 0)
        {
            GameOver();
        }

        if (isOut)
        {
            ball.ResettBall();
            Paddel.ResetPaddle();

        }
    }

    void GameOver()
    {
        ball.gameObject.SetActive(false);
        Paddel.gameObject.SetActive(false);
        brickSpawner.gameObject.SetActive(false);
        menuPanel.SetActive(true);
        audioSource.Pause();

        if (headTransform != null)
        {
            headTransform.localPosition = headStartPos;
        }

        gameStarted = false;
    }


    void Victory()
    {
        gameStarted = false;

        // توقف بازی
        ball.gameObject.SetActive(false);
        Paddel.gameObject.SetActive(false);
        brickSpawner.gameObject.SetActive(false);

        // پخش صدای ویکتوری
        audioSource.Stop();
        if (victorySource != null) victorySource.Play();

        headTransform.gameObject.SetActive(false);

        // تغییر تصویر آدمک
        if (playImage != null && victoryImage != null)
        {
                playImage.gameObject.SetActive(false);
                victoryImage.gameObject.SetActive(true);  
        }

           
        victoryPanel.SetActive(true);
    }
    
    
    
}
