using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;
    [HideInInspector] public int coinScore = 0;
    [HideInInspector] public int score = 0;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Text highScoreText;
    void Awake()
    {
        Instance = this;
    }
    public void GameOver()
    {
        int highScore = PlayerPrefs.GetInt("HighScore",0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore",highScore);
            PlayerPrefs.Save();
        }
        gameOverPanel.SetActive(true);
        finalScoreText.text = "SCORE : " + score;
        highScoreText.text = "BEST : " + highScore;

        Time.timeScale = 0f;
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Menu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 3);
    }
}
