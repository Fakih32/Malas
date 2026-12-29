using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Scores : MonoBehaviour
{
    private const string HighScorePrefKey = "HighScore";

    public static Scores instance;
    public int score;
    public int highScore;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject highScorePanel;
    public GameObject newHighScoreIndicator;
    public string highScorePrefix = "Best: ";

    private int sessionInitialHighScore;
    private bool beatPreviousHighScore;
    private int lastSeenScore;
    private int lastDisplayedScore = -1;
    private int lastDisplayedHighScore = -1;

    void Awake()
    {
        instance = this;
        highScore = PlayerPrefs.GetInt(HighScorePrefKey, 0);
        sessionInitialHighScore = highScore;
        beatPreviousHighScore = false;
        lastSeenScore = score;
    }

    void Start()
    {
        if (highScorePanel != null)
        {
            highScorePanel.SetActive(true);
        }

        if (newHighScoreIndicator != null)
        {
            newHighScoreIndicator.SetActive(false);
        }

        UpdateUI();
    }

    public void AddScore(int amount = 1)
    {
        score += amount;
        lastSeenScore = score;
        CheckAndSaveHighScore();
        UpdateUI();
    }

    public void ResetHighScore()
    {
        highScore = 0;
        sessionInitialHighScore = 0;
        beatPreviousHighScore = false;
        lastSeenScore = score;
        PlayerPrefs.DeleteKey(HighScorePrefKey);
        PlayerPrefs.Save();

        if (newHighScoreIndicator != null)
        {
            newHighScoreIndicator.SetActive(false);
        }

        UpdateUI();

        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayButtonClick();
        }
    }

    public void ToggleHighScorePanel()
    {
        if (highScorePanel != null)
        {
            highScorePanel.SetActive(!highScorePanel.activeSelf);

            if (SoundManager.instance != null)
            {
                SoundManager.instance.PlayButtonClick();
            }
        }
    }

    public void ShowHighScorePanel(bool visible)
    {
        if (highScorePanel != null)
        {
            highScorePanel.SetActive(visible);
        }
    }

    void Update()
    {
        if (score != lastSeenScore)
        {
            bool increased = score > lastSeenScore;
            lastSeenScore = score;
            if (increased && score > highScore)
            {
                CheckAndSaveHighScore();
            }
        }

        if (score != lastDisplayedScore || highScore != lastDisplayedHighScore)
        {
            UpdateUI();
        }
    }

    private void CheckAndSaveHighScore()
    {
        if (score <= highScore)
        {
            return;
        }

        highScore = score;
        PlayerPrefs.SetInt(HighScorePrefKey, highScore);
        PlayerPrefs.Save();

        if (!beatPreviousHighScore)
        {
            beatPreviousHighScore = true;

            if (newHighScoreIndicator != null)
            {
                newHighScoreIndicator.SetActive(true);
            }

            if (sessionInitialHighScore > 0 && SoundManager.instance != null)
            {
                SoundManager.instance.PlayNewHighScore();
            }
        }
    }

    private void UpdateUI()
    {
        lastDisplayedScore = score;
        lastDisplayedHighScore = highScore;

        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }

        if (highScoreText != null)
        {
            highScoreText.text = highScorePrefix + highScore.ToString();
        }
    }
}
