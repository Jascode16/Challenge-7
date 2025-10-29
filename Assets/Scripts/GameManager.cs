using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int best;
    public int score;

    public int currentStage = 0;

    public static GameManager singleton;

    public float timeLimit = 30f; // seconds per stage
    public float currentTime;
    public bool timerActive = false;

    // Start is called before the first frame update
    void Awake()
    {
        if (singleton == null)
        {
            singleton = this;
        }else if (singleton != this)
        {
            Destroy(gameObject);

        }
        //playerpref stores the highscore data even after closing the game
        best = PlayerPrefs.GetInt("Highscore");

        currentTime = timeLimit;
        timerActive = true;
    }

    public void NextLevel()
    {
        currentStage++;
        FindObjectOfType<BallController>().ResetBall();
        FindObjectOfType<HelixController>().LoadStage(currentStage);
        currentTime = timeLimit;
        timerActive = true;
        Debug.Log("Next Level Called");
    }

    public void RestartLevel()
    {
        Debug.Log("Game Over");
        //show ads
        singleton.score = 0;
        FindObjectOfType<BallController>().ResetBall();
        //Reload the stage
        currentTime = timeLimit;
        timerActive = true;
    }
    
    void Update()
    {
        if (timerActive)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0f)
            {
                timerActive = false;
                RestartLevel();
            }
        }
    }

    public void AddScore(int scoreToAdd)
    {
        score += scoreToAdd;

        if (score > best)
        {
            best = score;
            // store highscore/ best in playerprefs
            PlayerPrefs.SetInt("Highscore", score);
        }
    }
}
