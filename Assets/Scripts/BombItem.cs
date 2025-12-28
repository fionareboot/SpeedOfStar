using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombItem : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(gameObject, 5f);
        this.transform.position += Vector3.down * 3f * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Player"))
        {
            GameObject player_Prefabs = GameObject.FindWithTag("Player");
            Player player = player_Prefabs.GetComponent<Player>();
                GameObject manager_Obj = GameObject.Find("GameManager");
                GameManager manager = manager_Obj.GetComponent<GameManager>();

            if (player.bomb >=0 && player.bomb < 3)
            {
                player.bomb += 1;
                Destroy(this.gameObject);
            }
            else
            {
                manager.user_Score += 1000;
                Destroy(this.gameObject);
            }

        }
    }
}
