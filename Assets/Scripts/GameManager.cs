using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Keeps the score, updates the on-screen text and handles game over / restart.

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Text healthText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text weaponText;
    [SerializeField] private Text messageText;
    [SerializeField] private float controlsHintTime = 4f;

    private int score;
    private bool isGameOver;
    private float hintTimer;

    public int Score
    {
        get { return score; }
        private set
        {
            if (value < 0)
            {
                score = 0;
            }
            else
            {
                score = value;
            }
        }
    }

    public bool IsGameOver
    {
        get { return isGameOver; }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        Score = 0;
        isGameOver = false;
        hintTimer = controlsHintTime;
        SetText(messageText, "WASD MOVE   ·   MOUSE AIM   ·   CLICK / SPACE SHOOT");
    }

    private void Update()
    {
        UpdateHud();

        if (!isGameOver)
        {
            if (hintTimer > 0f)
            {
                hintTimer -= Time.deltaTime;
                if (hintTimer <= 0f)
                {
                    SetText(messageText, "");
                }
            }

            if (player != null && !player.IsAlive)
            {
                GameOver();
            }
        }
        else if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Restart();
        }
    }

    // Called by an Enemy when it is destroyed by a bullet
    public void AddScore(int amount)
    {
        Score = Score + amount;
    }

    private void UpdateHud()
    {
        if (player != null)
        {
            SetText(healthText, "HEALTH  " + player.Health + " / " + player.MaxHealth);
            SetText(weaponText, player.WeaponName.ToUpper());
        }
        SetText(scoreText, "SCORE  " + Score);
    }

    private void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        SetText(messageText, "THE SQUARE HAS FALLEN\nSCORE  " + Score + "\n\nPRESS R TO RESTART");
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetText(Text label, string value)
    {
        if (label != null)
        {
            label.text = value;
        }
    }
}
