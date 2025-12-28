using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Life_Item : MonoBehaviour
{
    Player player;
    GameObject player_Prefabs;
    GameManager manager;
    GameObject manager_Prefabs;
    void Start()
    {
        player_Prefabs = GameObject.Find("Player");
        player = player_Prefabs.GetComponent<Player>();
        manager_Prefabs = GameObject.Find("GameManager");
        manager = manager_Prefabs.GetComponent<GameManager>();
    }
    void Update()
    {
        this.transform.position += Vector3.down.normalized * 3f * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Player"))
        {
            if (player.life > 0 && player.life < 3)
            {
                player.life++;
                manager.life_UI[player.life-1].SetActive(true);
                Destroy(this.gameObject);
            }
            else
            {
                manager.user_Score += 2000;
                Destroy(this.gameObject);
            }
        }
    }
}
