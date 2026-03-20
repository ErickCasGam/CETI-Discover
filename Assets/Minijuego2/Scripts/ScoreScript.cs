using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText; 
    public TextMeshProUGUI highScoreText;
    public float incrementInterval = 5f; 
    public int highScore = 0;

    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore2", 0);
        PlayerPrefs.SetInt("Score",0); 
        StartCoroutine(IncrementScoreRoutine());
    }
    void Update()
    {
        scoreText.text = "Score: " + PlayerPrefs.GetInt("Score", 0);
        highScoreText.text = "High Score: " + highScore;

        if (PlayerPrefs.GetInt("Score", 0) > PlayerPrefs.GetInt("HighScore2", 0))
        {
            highScore = PlayerPrefs.GetInt("Score", 0);
            PlayerPrefs.SetInt("HighScore2", highScore);
            PlayerPrefs.Save();
        }
    }

     private IEnumerator IncrementScoreRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(incrementInterval);
            PlayerPrefs.SetInt("Score", (PlayerPrefs.GetInt("Score", 0)+1));
            PlayerPrefs.Save();
        }
    }
}
