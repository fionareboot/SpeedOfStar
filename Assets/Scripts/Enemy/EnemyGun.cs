using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGun : MonoBehaviour
{
    public GameObject enemyBul;
    GameObject player_Pos;
   
    // Start is called before the first frame update
    void Start()
    {

        player_Pos = GameObject.Find("Player");

    }

    // Update is called once per frame
    float time;
    void Update()
    {
        

        time += Time.deltaTime;
        
        if (time > 4f)
        {
            CreateBul();
            time = 0;
        }
    }

    void CreateBul()
    {
        if(player_Pos == null)
        {
            player_Pos = GameObject.Find("Player");
            return;
        }

        if (player_Pos.gameObject.activeInHierarchy)
        {
            GameObject bul = Instantiate(enemyBul, this.transform.position, this.transform.rotation);
            bul.GetComponent<EnemyBullet>().pos = player_Pos.transform.position - this.transform.position;
        }
    }
   
}
