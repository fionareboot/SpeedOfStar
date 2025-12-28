using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    Scene scene_Name;
    public AudioSource Audio;
    public AudioClip[] ClipList;
    public GameManager boss;
    void Start()
    {
        scene_Name = SceneManager.GetActiveScene();

        MainStage();
        Stage2();
        GameOver();
    }

    void MainStage()
    {
        if (scene_Name.name == "MainGameScene")
        {
            Audio.clip = ClipList[1];
            Audio.Play();
            Audio.loop = true;
            StartCoroutine(VolumeAdder());
        }
    }

    void Stage2()
    {
        if (scene_Name.name == "MainGameStage2")
        {
            Audio.clip = ClipList[2];
            Audio.Play();
            Audio.loop = true;
            StartCoroutine(VolumeAdder());
        }
    }

    public void makeShock(string gameObjectName)
    {
        GameObject temp = GameObject.Find(gameObjectName);
        AudioSource tempAudio = temp.GetComponent<AudioSource>();

        tempAudio.clip = ClipList[8];
        tempAudio.PlayOneShot(tempAudio.clip);
    }

    void GameOver()
    {
        if(scene_Name.name == "GameOverScene")
        {
            Audio.clip = ClipList[6];
            Audio.Play();
            Audio.loop = true;
            StartCoroutine(VolumeAdder());
        }
    }

    public IEnumerator VolumeAdder()
    {
        while (Audio.volume<=0.3f)
        {
            yield return new WaitForSeconds(0.1f);
            Audio.volume += 0.01f;
        }
    }
}
