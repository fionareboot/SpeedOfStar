using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombPlane : MonoBehaviour
{

    GameManager mis;
    GameObject gameManager;
    AudioSource audio;
    GameObject soundPrefabs;
    SoundManager sound_manger;
    void Start()
    {
        soundPrefabs = GameObject.Find("sound");
        sound_manger = soundPrefabs.GetComponent<SoundManager>();

        this.gameObject.AddComponent<AudioSource>();
        audio = GetComponent<AudioSource>();

        audio.clip = sound_manger.ClipList[14];
        audio.PlayOneShot(audio.clip);

        gameManager = GameObject.Find("GameManager");
        mis = gameManager.GetComponent<GameManager>();
    }

    void Update()
    {
        this.transform.position += this.transform.up.normalized * 10f *Time.deltaTime;
    }

    
    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.name.Contains("PlaneCollider"))
        {
            Destroy(this.gameObject);
        }
        if (col.gameObject.name.Contains("MissileCollider"))
        {
            Instantiate(mis.bombMissile,mis.missile_Pos.position, mis.missile_Pos.rotation);
        }
    }
   
}
