using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PointsManager : MonoBehaviour
{
    public static PointsManager instance;

    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI HighScoreText;

    int score = 0;
    int highscore = 0;
    // Start is called before the first frame update
    private void Awake()
    {
       instance = this;
    }
    void Start()
    {
        highscore = PlayerPrefs.GetInt("highscore", 0);
        ScoreText.text = score.ToString() + ": POINTS";
        HighScoreText.text = "HIGHSCORE: " + highscore.ToString();
    }

  public void AddPoints()
    {
        score += 100;
        ScoreText.text = score.ToString() + ": POINTS";
        if(highscore < score)
        {
          PlayerPrefs.SetInt("highscore", score);
        }

    }
}
