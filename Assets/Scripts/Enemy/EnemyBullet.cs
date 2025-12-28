using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public int damage;
    public float speed;
    GameObject player;
    public Vector3 pos;

    // Start is called before the first frame update
    void Start()
    {
        damage = 1;
        speed = 3;
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        Bul_Movement();    
    }

    void Bul_Movement()
    {
        this.transform.position += pos.normalized * speed * Time.deltaTime;
    }

    

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Player"))
        {

            Player player = col.GetComponent<Player>();
            if(player.isRespawn==true)
            {
                return;
            }
            player.hp -= damage;
            Destroy(this.gameObject);

        }
        if(col.gameObject.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
    }
}
