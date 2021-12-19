using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
  \IAMAGARBAGE/
   \   2333  /
    \ >   < /
     \  Z  /
      \___/
*/

public enum GarbageType
{
    HazardousWaste = 1,      //160 有害垃圾
    RecyclableWaste = 2,     //215 可回收物
    HouseholdFoodWaste = 3,  //190 湿垃圾
    ResidualWaste = 4        //140 干垃圾
}

public class ClassificationManager : MonoBehaviour
{
    private static ClassificationManager _instance;

    [Header("Bool")]
    public bool canStart = false;
    public bool needTips = false;

    [Header("Prefabs")]
    public GameObject tipsEffect;

    int score = 0;
    int wrong = 0;

    [Header("UI")]
    public Slider timeSlider;
    float value = 15;

    [Header("Text")]
    public Text garbageText;//辣鸡名称
    public Text questionText;//提示
    public Text countdownText;//倒计时
    public Text scoreText;//分数
    public Text wrongText;//错误数
    public Text answerText;//回答正误

    [Header("Transform")]
    public Transform spawnPos;//垃圾生成位置

    [Header("Garbage")]
    public Garbage TargetGarbage;
    public Garbage[] garbages;

    GarbageType TargetGarbageType;

    [Header("垃圾桶")]
    public GameObject[] trashs;//垃圾桶

    [Header("Audio")]
    public AudioClip[] clips;
    AudioSource aud;

    Coroutine gameCor;
    Coroutine targetTipsCor;
    int corCount = 0;

    public static ClassificationManager Instance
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
        aud = GetComponent<AudioSource>();
        garbageText.text = "考考你";
        questionText.text = "这是什么垃圾?";
        countdownText.text = "Go!";
        scoreText.text = "得分：0";
        wrongText.text = "错误：0";
        answerText.text = "ComeOn!";
        foreach (var item in trashs)
        {
            item.GetComponent<Collider>().enabled = false;
        }
    }

    public void StartGame()
    {
        foreach (var item in trashs)
        {
            item.GetComponent<Collider>().enabled = true;
        }
        gameCor = StartCoroutine(StartAQuestion());
        questionText.text = "是什么垃圾?";
    }

    public void StopGame()
    {
        if (TargetGarbage != null)
        {
            Destroy(TargetGarbage.gameObject);
        }
        TargetGarbage = null;
        StopAllCoroutines();
        garbageText.text = "暂停";
        questionText.text = "这是什么垃圾?";
        countdownText.text = "Go!";
        answerText.text = "ComeOn!";
        foreach (var item in trashs)
        {
            item.GetComponent<Collider>().enabled = false;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SpawnAGarbage()
    {
        int index = Random.Range(0, garbages.Length);
        Garbage questionGarbage = Instantiate(garbages[index], spawnPos.position, garbages[index].transform.rotation, spawnPos);
        TargetGarbage = questionGarbage;
        TargetGarbageType = questionGarbage.garbageType;
        garbageText.text = questionGarbage.garbageName;
        targetTipsCor = StartCoroutine(SpawnTipsEffect(questionGarbage.effectY));
    }

    public IEnumerator SpawnTipsEffect(float y)
    {
        yield return new WaitForSeconds(3);
        while (needTips)
        {
            GameObject eff = Instantiate(tipsEffect, spawnPos.position, Quaternion.identity, spawnPos);
            eff.transform.localRotation = Quaternion.Euler(new Vector3(0, y, 0));
            Destroy(eff, 3f);
            yield return new WaitForSeconds(2);
        }
    }

    IEnumerator StartAQuestion()
    {
        corCount++;
        if (corCount != 1)
        {
            StopCoroutine(targetTipsCor);
        }
        SpawnAGarbage();
        for (float i = 15; i > -1; i--)
        {
            value = i;
            timeSlider.value = value;
            if (i == 0)
            {
                answerText.text = "未作答";
                Miss();
            }
            countdownText.text = i.ToString() + "s";
            yield return new WaitForSeconds(1f);
        }
        answerText.text = "ComeOn!";
    }

    public bool CheckAnswer(GarbageType trashType)
    {
        if (trashType == TargetGarbageType)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Right()
    {
        answerText.text = "正确";
        score++;
        scoreText.text = "得分：" + score;
        PlayAudio(clips[0]);
        Destroy(TargetGarbage.gameObject);
        TargetGarbage = null;
        StopAllCoroutines();
        StartCoroutine(StartAQuestion());
    }

    public void Wrong()
    {
        answerText.text = "错误";
        wrong++;
        wrongText.text = "错误：" + wrong;
        PlayAudio(clips[1]);
        Destroy(TargetGarbage.gameObject);
        TargetGarbage = null;
        StopAllCoroutines();
        StartCoroutine(StartAQuestion());
    }

    public void Miss()
    {
        answerText.text = "失误";
        wrong++;
        wrongText.text = "错误：" + wrong;
        PlayAudio(clips[2]);
        Destroy(TargetGarbage.gameObject);
        TargetGarbage = null;
        StopAllCoroutines();
        StartCoroutine(StartAQuestion());
    }

    public void PlayAudio(AudioClip clip)
    {
        aud.clip = clip;
        aud.Play();
    }

    public void PickUpArrow()
    {
        canStart = true;
        questionText.text = "大喊`开始游戏`试试吧！";
    }

    public void DropDownArrow()
    {
        canStart = false;
        questionText.text = "用扳机键抓起弓箭";
    }
}