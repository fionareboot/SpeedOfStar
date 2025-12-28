using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombMissile : MonoBehaviour
{

    GameManager manager;
    GameObject manager_Obj;

    

    void Start()
    {
        manager_Obj = GameObject.Find("GameManager");
        manager = manager_Obj.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("MissileTrigger"))
        {
           
            Instantiate(manager.bombEffect, manager.bombEffect_Pos.position, manager.bombEffect_Pos.rotation);
            Destroy(this.gameObject);
        }
    }
}
