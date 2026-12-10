using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    GameObject timerText;
    GameObject moneyText;
    float time = 60.0f;
    int money = 0;

    // 角色接到錢幣時呼叫
    public void GetMoney(int value)
    {
        this.money += value;
    }

    void Start()
    {
        Time.timeScale = 1;
        this.timerText = GameObject.Find("Time");
        this.moneyText = GameObject.Find("Money");
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        this.time -= Time.deltaTime;
        if (this.time < 0)
        {
            this.time = 0;
            Time.timeScale = 0; // 時間到，停止遊戲
            this.timerText.GetComponent<TextMeshProUGUI>().text = "Time Up!";
        }
        else
        {
            this.timerText.GetComponent<TextMeshProUGUI>().text = this.time.ToString("F1");
        }
        this.moneyText.GetComponent<TextMeshProUGUI>().text = "$ " + this.money.ToString();
    }
}
