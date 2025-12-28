using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Particle : MonoBehaviour
{

    GameObject tempAudio;
    SoundManager soundManager;

    AudioSource audio;
    // Start is called before the first frame update
    void Start()
    {
        tempAudio = GameObject.Find("sound");
        soundManager = tempAudio.GetComponent<SoundManager>();

        this.gameObject.AddComponent<AudioSource>();
        audio = this.gameObject.GetComponent<AudioSource>();

        audio.clip = soundManager.ClipList[9];
        audio.volume = 0.4f;
        audio.PlayOneShot(audio.clip);
    }

    // Update is called once per frame
    void Update()
    {
        Destroy(this.gameObject,1f);
    }


}
