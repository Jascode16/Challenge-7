using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text testScore;
    [SerializeField] private TMP_Text testBest;

    [SerializeField] private TMP_Text timerText;
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        testBest.text = "Best: " + GameManager.singleton.best;
        testScore.text = "Score: " + GameManager.singleton.score;

        if (timerText != null && GameManager.singleton.timerActive)
        {
            timerText.text = "Time: " + Mathf.Ceil(GameManager.singleton.currentTime).ToString();
        }
    }
}
