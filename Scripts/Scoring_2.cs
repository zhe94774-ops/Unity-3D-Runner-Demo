using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scoring_2 : MonoBehaviour
{
    private int coinScore;
    private float score;
    private float displayScore;   
    public Text coinScoreText;
    public Text scoreText;
    private float lastZ;
    void Start()
    {
        coinScoreText.text = "COIN : 0";
        scoreText.text = "SCORE : 0";
        lastZ = transform.position.z;
    }
    void Update()
    {
        float step = transform.position.z - lastZ;
        lastZ = transform.position.z;

        if (step > 0)
        {
            score += step * 2f;  //分数系数
            displayScore = Mathf.Lerp(displayScore,score,0.3f);  //追赶速度

            ScoreManager.Instance.score = Mathf.FloorToInt(displayScore); 

            scoreText.text = "SCORE : " + Mathf.FloorToInt(displayScore);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Coin")
        {
            Audiomanager.instance.PlaySfx(2);
            coinScore++;

            coinScoreText.text = "COIN : " + coinScore;
            ObjectPoolManager.Instance.ReturnObstacle(other.gameObject);
        }
    }
}
