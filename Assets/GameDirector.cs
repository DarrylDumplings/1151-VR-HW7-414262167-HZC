using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public GameObject gameOverText;

    [Header("Setting")]
    public float timeLimit = 60f;

    int score = 0;
    float timeLeft;

    public bool IsGameOver { get; private set; }

    void Start()
    {
        timeLeft = timeLimit;
        IsGameOver = false;
        if (gameOverText != null) gameOverText.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            GameOver();
        }
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        score += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    void GameOver()
    {
        IsGameOver = true;
        if (gameOverText != null)
        {
            TMP_Text label = gameOverText.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = "Money gained: " + score;
            gameOverText.SetActive(true);
        }

        ItemGenerator generator = FindFirstObjectByType<ItemGenerator>();
        if (generator != null) generator.enabled = false;

        foreach (ItemDrop drop in FindObjectsByType<ItemDrop>(FindObjectsSortMode.None))
        {
            drop.enabled = false;
        }
    }
}