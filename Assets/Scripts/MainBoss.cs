using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainBoss : MonoBehaviour
{
    GameObject gameManager_Prefabs;
    GameManager gameManager;

    public bool bossIsDead = false;
    public GameObject Quake_Particle;
    public bool Quake_Activate;
    GameObject temp;

    GameObject parent_Crash;
    public Transform[] Crash_Pos;
    public Transform Return_Point;
    public int boss_Hp;

    float crash_Speed;
    string crash_patt;

    string[] rand_Patt;
    [SerializeField]
    bool isCrashAct;
    bool isCameraShakeAct;

    public int Score;
    float posX;
    float posY;

    SpriteRenderer boss_Sp_Ch;
    GameObject soundManager_Prefabs;
    SoundManager soundManager;

    Transform endPoint;

    AudioSource laught_Audio;
    void Awake()
    {
        this.gameObject.AddComponent<AudioSource>();
        laught_Audio = GetComponent<AudioSource>();
        endPoint = GameObject.Find("BackToOriginPoint").transform;

        soundManager_Prefabs = GameObject.Find("sound");
        soundManager = soundManager_Prefabs.GetComponent<SoundManager>();
        soundManager.Audio.volume=0;
        soundManager.Audio.clip = soundManager.ClipList[0];
        soundManager.Audio.Play();
        soundManager.Audio.loop = true;
        StartCoroutine(soundManager.VolumeAdder());

        parent_Crash = GameObject.Find("CrashPointArray");
        Crash_Pos[0] = parent_Crash.transform.GetChild(0).transform;
        Crash_Pos[1] = parent_Crash.transform.GetChild(1).transform;
        Crash_Pos[2] = parent_Crash.transform.GetChild(2).transform;
        Return_Point = GameObject.Find("BackToOriginPoint").transform;

        boss_Sp_Ch = this.gameObject.GetComponent<SpriteRenderer>();

        gameManager_Prefabs = GameObject.Find("GameManager");
        gameManager = gameManager_Prefabs.GetComponent<GameManager>();

        Mathf.Clamp(posX, -2, 2);
        Mathf.Clamp(posY, -2, 2);
        rand_Patt = new string[3] { "Right", "Left", "Center" };
        crash_Speed = 0.2f;

        Score = 1000000;
        laught_Audio.clip = soundManager.ClipList[15];
    }

    private void Start()
    {
        StartCoroutine(patternDelay());
    }

    void Update()
    {
        posX = Random.value;
        posY = Random.value;
        Debug.Log(crash_patt);
        BossCrashSkill();
        BackPoint();
        lerp();
        if(boss_Hp<=0)
        {
            gameManager.user_Score += Score;
            bossIsDead = true;
            GameObject particle = Instantiate(gameManager.boss_Die_Particle, this.transform.position, this.transform.rotation);
            particle.AddComponent<AudioSource>();
            AudioSource audio=particle.GetComponent<AudioSource>();

            audio.clip = soundManager.ClipList[9];
            audio.PlayOneShot(audio.clip);

            gameManager.isBossSpawn = false;
            Destroy(this.gameObject);
        }
    }

    void lerp()
    {
        float dir = Vector2.Distance(this.transform.position, endPoint.position);

        Debug.Log(dir);
        Debug.DrawLine(this.transform.position, endPoint.position, Color.black);
        if (dir <= 0)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, endPoint.position, 0.1f);
        } 
    }
    void BossCrashSkill()
    {
        if (isCrashAct == true)
        {
            if (crash_patt.Contains("Left"))
            {
                this.transform.position = Vector2.MoveTowards(this.transform.position, Crash_Pos[1].transform.position, crash_Speed);
            }
            else if (crash_patt.Contains("Right"))
            {
                this.transform.position = Vector2.MoveTowards(this.transform.position, Crash_Pos[2].transform.position, crash_Speed);
            }
            else if (crash_patt.Contains("Center"))
            {
                this.transform.position = Vector2.MoveTowards(this.transform.position, Crash_Pos[0].transform.position, crash_Speed);
            }
        }
    }

    void BackPoint()
    {
        if (isCrashAct == false)
        {
            this.transform.position = Vector2.Lerp(this.transform.position, Return_Point.position, 0.05f);
        }
    }

    public void DamageSprite()
    {
        boss_Sp_Ch.color = Color.red;
        StartCoroutine(CommonSprite());
    }
    IEnumerator CommonSprite()
    {
        yield return new WaitForSeconds(0.1f);
        boss_Sp_Ch.color = Color.white;
    }

    IEnumerator patternDelay()
    {
        while (true)
        {
            int random = Random.Range(0, 3);
            crash_patt = rand_Patt[random];
            yield return new WaitForSeconds(10f);
        }
    }

    IEnumerator returnDelay()
    {
        yield return new WaitForSeconds(3f);
        isCrashAct = true;
    }

    IEnumerator CameraShake()
    {
        while (isCameraShakeAct == true)
        {
            Camera.main.transform.position = new Vector3(posX, posY, -1);
            Camera.main.transform.eulerAngles = new Vector3(0, 0, posX);
            yield return null;
            StartCoroutine(ShakeStop());
        }
    }
    IEnumerator ShakeStop()
    {
        yield return new WaitForSeconds(0.1f);
        isCameraShakeAct = false;
        Camera.main.transform.position = new Vector3(0, 0, -1);
        Camera.main.transform.eulerAngles = new Vector3(0, 0, 0);

    }
    IEnumerator DelayQuakeParticle()
    {
        yield return new WaitForSeconds(0.4f);
        Destroy(temp.gameObject);
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Crash"))
        {
            soundManager.makeShock(col.gameObject.name);
            isCameraShakeAct = true;
            StartCoroutine(CameraShake());
            isCrashAct = false;
            if (crash_patt.Contains("Left"))
            {
                temp = Instantiate(Quake_Particle, Crash_Pos[1].transform.position, Crash_Pos[1].transform.rotation);
            }
            if (crash_patt.Contains("Center"))
            {
                temp = Instantiate(Quake_Particle, Crash_Pos[0].transform.position, Crash_Pos[0].transform.rotation);
            }
            if (crash_patt.Contains("Right"))
            {
                temp = Instantiate(Quake_Particle, Crash_Pos[2].transform.position, Crash_Pos[2].transform.rotation);
            }
        }

        if (col.gameObject.CompareTag("Return"))
        {
            laught_Audio.PlayOneShot(laught_Audio.clip);
            StartCoroutine(returnDelay());
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Crash"))
        {
            StartCoroutine(DelayQuakeParticle());
        }
    }
}
