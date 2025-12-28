using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LALA_ITEM : MonoBehaviour
{
    GameObject manager_Obj;
    GameManager manager;
    // Start is called before the first frame update
    void Start()
    {
        manager_Obj = GameObject.Find("GameManager");
        manager = manager_Obj.GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(this.gameObject, 5f);
        this.transform.position += Vector3.down.normalized * 3f * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Player"))
        {
            manager.gun_Item_Active = true;     
            for(int i=0; i<=2; i++)
            {
                manager.gun[i].SetActive(false);
            }
            for(int i=0; i<=1; i++)
            {
                manager.LALA[i].SetActive(true);
            }
            Destroy(this.gameObject);
        }
        if (manager.gun_Item_Active == true && col.gameObject.CompareTag("Player"))
        {
            manager.user_Score += 500;
            Destroy(this.gameObject);
        }
        if (col.gameObject.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
        }
    }
}
