using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
      private static GameManager _instance;

      static int score = 0;
      public float gameTime = 60;

      public Text timeText;
      public Text scoreText;
      public Text tipsText;

      public GameObject[] objs;
      public Transform objPos;
      float timer = 3;
      float temptime = 3;

      public static GameManager Instance
      {
            get
            {
                  return _instance;
            }

            set
            {
                  _instance = value;
            }
      }

      private void Awake()
      {
            _instance = this;
      }

      private void Start()
      {
            scoreText = GameObject.Find("ScoreText").GetComponent<Text>();
            Instantiate(objs[Random.Range(0, objs.Length)], objPos.position, Quaternion.identity);
      }

      private void Update()
      {
            if (gameTime < 0)
            {
                  print("结束");
                  timeText.text = "时间：0s";
                  scoreText.text = "时间到，游戏结束。得分：" + score ;
                  return;
            }
            gameTime -= Time.deltaTime;
            timeText.text = "时间：" + gameTime.ToString("F1") + "s";

            if (timer < 0)
            {
                  timer = temptime;
                  temptime -= Time.deltaTime * 5;
                  if (temptime < 0.5f)
                  {
                        temptime = 1f;
                  }
                  GameObject aa = Instantiate(objs[Random.Range(0, objs.Length)], objPos.position, Quaternion.identity);
                  Destroy(aa, 5f);
            }
            timer -= Time.deltaTime;
      }

      public void UpdateScore(int value)
      {
            score += value;
            scoreText.text = "得分：" + score;
      }

      public void ShowTips(string tips,Vector3 pos)
      {
            tipsText.text = tips;
            tipsText.transform.position = pos;
      }
}
