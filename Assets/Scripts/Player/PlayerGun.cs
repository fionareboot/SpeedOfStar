using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGun : MonoBehaviour
{
    public GameObject primary_Bullet;
    

    GameObject manager_Obj;
    GameManager manager;
   
    void Start()
    {
        manager_Obj = GameObject.Find("GameManager");
        manager = manager_Obj.GetComponent<GameManager>();
    }

    
    float time;
    void Update()
    {
        time += Time.deltaTime;

        if (manager.gun_Item_Active == false)
        {
            if (time >= 0.5f)
            {
                Fire();
                time = 0;
            }
        }

    }
       
        
        
    

    void Fire()
    {
        SoundManager sound = GameObject.Find("sound").GetComponent<SoundManager>();
        GameObject primary_bul = Instantiate(primary_Bullet, this.transform.position, this.transform.rotation);
        primary_bul.gameObject.AddComponent<AudioSource>();
        primary_bul.name = "PrimaryBullet";
        AudioSource audio = primary_bul.GetComponent<AudioSource>();
        audio.volume = 0.05f;
        audio.clip = sound.ClipList[13];
        audio.PlayOneShot(audio.clip);
        Debug.Log("asf");
    }
    
}
