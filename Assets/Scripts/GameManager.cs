using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{

    private int score;
    private float time;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI TimeText;
    [SerializeField] private GameObject gameoverPanel;
    public bool GameOver;

    private void Start()
    {
        GameOver = false;
    }

    private void Update()
    {
        if (!GameOver)
        {
            time += Time.deltaTime;
            TimeText.text = time.ToString("0");
        }
        scoreText.text = "Score: " + score.ToString();
        if(GameOver)
        {
            gameoverPanel.SetActive(true);
        }
    }

    public void AddScore(int ScoreToAdd)
    {
        score += ScoreToAdd;
    }

    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
