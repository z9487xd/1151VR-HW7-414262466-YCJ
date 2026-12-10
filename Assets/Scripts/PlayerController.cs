using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public AudioClip coinSE;
    public float speed = 6.0f;   // 左右移動速度
    AudioSource aud;
    GameObject director;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.aud = GetComponent<AudioSource>();
        this.director = GameObject.Find("GameDirector");
    }

    void Update()
    {
        if (Time.timeScale == 0) return; // 時間到就不能動

        // 左右方向鍵移動
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(-this.speed * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(this.speed * Time.deltaTime, 0, 0);
        }

        // 不要走出畫面
        float x = Mathf.Clamp(transform.position.x, -4.0f, 4.0f);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }

    // 接到錢幣
    void OnTriggerEnter(Collider other)
    {
        ItemController item = other.GetComponent<ItemController>();
        if (item == null) return; // 不是錢幣（例如地板）就不管

        this.aud.PlayOneShot(this.coinSE);
        this.director.GetComponent<GameDirector>().GetMoney(item.money);
        Destroy(other.gameObject);
    }
}
