using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LALA_Gun : MonoBehaviour
{

    public GameObject LALA;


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

        if (manager.gun_Item_Active == true)
        {
            if (time >= 0.2f)
            {
                Fire();
                time = 0;
            }
        }
    }





    void Fire()
    {
        SoundManager sound = GameObject.Find("sound").GetComponent<SoundManager>();
        GameObject LALA_Bul = Instantiate(LALA, this.transform.position, this.transform.rotation);

        LALA_Bul.gameObject.AddComponent<AudioSource>();
        LALA_Bul.name = "LALABullet";
        AudioSource audio = LALA_Bul.GetComponent<AudioSource>();
        audio.volume = 0.1f;
        audio.clip = sound.ClipList[11];
        audio.PlayOneShot(audio.clip);
        Debug.Log("asf");
    }
}
