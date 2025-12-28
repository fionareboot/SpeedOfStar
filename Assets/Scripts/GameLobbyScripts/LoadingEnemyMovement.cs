using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingEnemyMovement : MonoBehaviour
{
    public List<GameObject> enemy = new List<GameObject>();
    float speed;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        for(int i =0; i<enemy.Count;i++)
        {
            speed = Random.Range(1f, 10f);
            enemy[i].transform.position += this.transform.up * speed  * Time.deltaTime;
            
            if (enemy[i].transform.position.y > 12f)
            {
                enemy[i].transform.position = new Vector3(Random.Range(-7f, 7f), Random.Range(-10f, -6f), 0);
            }
        
        }
        
    }
}
