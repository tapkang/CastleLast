using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Stats")]
    public int gold = 200;
    public int lives = 20;
    public int wave = 0;
    public bool isGameOver = false;

    [Header("UI")]
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI waveText;
    public GameObject gameOverPanel;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI();
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }

    public void LoseLife(int amount = 1)
    {
        lives -= amount;
        UpdateUI();
        if (lives <= 0)
        {
            isGameOver = true;
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
        }
    }
    public void StageClear()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            // GameOver 텍스트를 Stage Clear로 변경
            TMPro.TextMeshProUGUI text = gameOverPanel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (text != null) text.text = "Stage Clear!";
        }
    }

    public void SetWave(int w)
    {
        wave = w;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (goldText) goldText.text = "Gold: " + gold;
        if (livesText) livesText.text = "Lives: " + lives;
        if (waveText) waveText.text = "Wave: " + wave;
    }
}