using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public int money = 10;          // 金幣 1000、銀幣 100、銅幣 10
    public float dropSpeed = -0.03f;

    void Update()
    {
        if (Time.timeScale == 0) return; // 時間到就停住

        transform.Translate(0, this.dropSpeed, 0, Space.World);
        transform.Rotate(0, 3, 0);       // 轉一轉比較像錢幣

        // 掉出畫面就刪掉
        if (transform.position.y < -1.0f)
        {
            Destroy(gameObject);
        }
    }
}
