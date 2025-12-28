using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    GameManager manager;
    GameObject manager_Obj;
    public float speed;
    public int damage;

   
    private void Awake()
    {
        manager_Obj = GameObject.Find("GameManager");
        manager = manager_Obj.GetComponent<GameManager>();

        damage = 1;
        speed = 7f;
    }
    


    float time;
    void Update()
    {
        bullet_Movement();
      
            time += Time.deltaTime;
            if (time > 0.5f)
            {
                Destroy(this.gameObject);
            }
        
        
    }

    void bullet_Movement()
    {
        this.transform.position += this.transform.up.normalized * speed * Time.deltaTime;
    }


    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Enemy"))
        {
            SlimeEnemy enemy = col.gameObject.GetComponent<SlimeEnemy>();
            enemy.hp -= damage;
            Destroy(this.gameObject);
            enemy.DamageSprite();
           
        }

        if (col.gameObject.CompareTag("Boss"))
        {
            MainBoss boss = col.gameObject.GetComponent<MainBoss>();
            boss.boss_Hp -= damage;
            Destroy(this.gameObject);
            boss.DamageSprite();
        }


    }
}
