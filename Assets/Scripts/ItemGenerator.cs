using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject copperPrefab;
    public float interval = 0.8f;   // 幾秒生一個
    public float speed = -0.04f;    // 掉落速度（負的往下）
    public int goldRate = 1;        // 10 個裡面有幾個金幣
    public int silverRate = 3;      // 10 個裡面有幾個銀幣（剩下的是銅幣）
    float delta = 0;

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.interval)
        {
            this.delta = 0;
            GameObject item;
            int dice = Random.Range(1, 11);
            if (dice <= this.goldRate)
            {
                item = Instantiate(goldPrefab);
            }
            else if (dice <= this.goldRate + this.silverRate)
            {
                item = Instantiate(silverPrefab);
            }
            else
            {
                item = Instantiate(copperPrefab);
            }
            // 畫面由左到右隨機一個位置
            float x = Random.Range(-4.0f, 4.0f);
            item.transform.position = new Vector3(x, 6, 0);
            item.GetComponent<ItemController>().dropSpeed = this.speed;
        }
    }
}
