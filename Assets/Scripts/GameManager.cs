using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
public class GameManager : MonoBehaviour
{
    [Header("적 프리팹 ")]
    [SerializeField]
    GameObject[] enemyCate;

    [Header("Scene 매니저")]
    Scene loading_Scene;

    [Header("페이드 인 아웃 매니저")]
    [SerializeField]
    Image fadeOut;
    [SerializeField]
    GameObject fade_UI;
    [SerializeField]
    Image fadeIn;

    [Header("보스 매니저")]
    public MainBoss boss;
    public bool isBossSpawn;
    GameObject boss_Prefabs;

    [Header("파티클 매니저")]
    public GameObject die_Particle;
    public GameObject boss_Die_Particle;

    [Header("플레이어 매니저")]
    public Transform player_Spawn_Point;
    [SerializeField]
    Player player;
    public GameObject player_prefabs;

    [Header("아이템 종합")]
    public GameObject[] Items;

    [Header("총기 아이템")]
    public GameObject gun_Item;
    public bool gun_Item_Active;
    public GameObject[] gun;
    public GameObject[] LALA;

    [Header("폭탄 매니저")]
    public GameObject bombMissile;
    public Transform missile_Pos;
    public GameObject bombEffect;
    public Transform bombEffect_Pos;

    [Header("점수 UI")]
    public int user_Score;
    public int user_High_Score;
    public Text user_Bomb_UI;
    public Text user_Score_UI;
    public Text user_High_Score_UI;
    public GameObject[] life_UI;

    [Header("스테이지 UI")]
    Text stage_UI;
    GameObject text_UI;
    int stage_num;

    [Header("GameOver UI")]

    public Text user_S;
    public Text high_S;
    public int score;

    void Start()
    {
        loading_Scene = SceneManager.GetActiveScene();

        if(loading_Scene.name == "MainGameScene")
        {
            user_Score = 0;
        }

        if(loading_Scene.name == "GameOverScene")
        {
            score = PlayerPrefs.GetInt("Save_High_Score");
            PlayerPrefs.SetInt("Save", score);

            fade_UI = GameObject.Find("FadeIn");
            fadeIn = fade_UI.GetComponent<Image>();
            StartCoroutine(FadeIn());

            user_Score = PlayerPrefs.GetInt("Save_Score");
            user_High_Score = PlayerPrefs.GetInt("Save_High_Score");

            high_S.text = "HIGH SCORE : " + String.Format("{0:n0}", user_High_Score);
            user_S.text = "YOUR SCORE : " + String.Format("{0:n0}", user_Score);

            StartCoroutine(flashText());
        }

        if(loading_Scene.name == "MainGameScene")
        {
            fade_UI = GameObject.Find("FadeIn");

            fadeIn = fade_UI.GetComponent<Image>();
            StartCoroutine(FadeIn());

            StartCoroutine(StageControll(1));
        }

        if(loading_Scene.name == "MainGameStage2")
        {
            user_Score = PlayerPrefs.GetInt("Save_Score");
            user_High_Score = PlayerPrefs.GetInt("Save_High_Score");
            fade_UI = GameObject.Find("FadeIn");

            fadeIn = fade_UI.GetComponent<Image>();
            StartCoroutine(FadeIn());

            StartCoroutine(StageControll(2));
        }

        if(loading_Scene.name == "MainGameStage2" || loading_Scene.name == "MainGameScene")
        {
            text_UI = GameObject.Find("StageUI");
            stage_UI = text_UI.GetComponent<Text>();
        }

        fade_UI = GameObject.Find("FadeOut");
        fadeOut = fade_UI.GetComponent<Image>();

        Cursor.visible = false;
    }
    float s_Time;
    void Update()
    {
        PlayerPrefs.SetInt("Save_Score", user_Score);
        PlayerPrefs.SetInt("Save_High_Score", user_High_Score);

        if(loading_Scene.name == "MainGameScene" || loading_Scene.name == "MainGameStage2")
        {
            s_Time += Time.deltaTime;

            enemyCate = GameObject.FindGameObjectsWithTag("Enemy");

            if(enemyCate.Length == 0 && s_Time > 55f)
            {
                if(loading_Scene.name == "MainGameScene")
                {
                    StartCoroutine(FadeOut("MainGameStage2"));
                }
                s_Time = 0;
            }

            if(loading_Scene.name == "MainGameStage2")
            {
                if(isBossSpawn == true)
                {

                    boss_Prefabs = GameObject.Find("MainBoss");
                    boss = boss_Prefabs.GetComponent<MainBoss>();
                }

                if(boss.bossIsDead == true)
                {
                    isBossSpawn = false;
                    GameClearScene();
                }
            }

            ScoreController();
            BombController();

            if(player.isDie == true)
            {
                GameOverScene();
            }
        }

        CursorControll();
        LoadingSceneChecker();

        if(loading_Scene.name == "GameOverScene")
        {
            if(Input.GetKeyDown(KeyCode.R))
            {
                StartCoroutine(FadeOut("GameLobby"));
            }
        }
    }

    public void GameOverScene()
    {
        SoundManager sound_;
        sound_ = GameObject.Find("sound").GetComponent<SoundManager>();
        sound_.Audio.clip = sound_.ClipList[3];
        sound_.Audio.PlayOneShot(sound_.Audio.clip);
        StartCoroutine(ForDeadFadeOut("GameOverScene"));
    }

    public void GameClearScene()
    {
        SoundManager sound_;
        sound_ = GameObject.Find("sound").GetComponent<SoundManager>();
        sound_.Audio.clip = sound_.ClipList[7];
        sound_.Audio.PlayOneShot(sound_.Audio.clip);
        StartCoroutine(ForDeadFadeOut("GameOverScene"));
    }

    public void ScoreController()
    {
        user_High_Score = PlayerPrefs.GetInt("Save");

        if(user_Score >= user_High_Score)
        {
            user_High_Score = user_Score;
        }
        user_Score_UI.text = "Score\n" + string.Format("{0:n0}", user_Score);

        user_High_Score_UI.text = "High Score\n" + string.Format("{0:n0}", user_High_Score);
    }
    public void BombController()
    {
        user_Bomb_UI.text = "BOMB\n X " + player.bomb;
    }

    public void LifeUI()
    {
        life_UI[player.life - 1].SetActive(false);
        player.hp = 1;
        player.gameObject.SetActive(false);
        player.gameObject.transform.position = player_Spawn_Point.transform.position;
        Invoke("Respawn", 1f);
    }
    public void Respawn()
    {
        player.gameObject.SetActive(true);
    }
    void LoadingSceneChecker()
    {
        if(loading_Scene.name == "GameLobby")
        {
            if(Input.GetButtonDown("Submit"))
            {
                FadeController();
            }
        }
    }
    void FadeController()
    {
        StartCoroutine(FadeOut("MainGameScene"));
    }
    public void CursorControll()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.visible = true;
        }
        if(Input.GetKeyDown(KeyCode.H))
        {
            Cursor.visible = false;
        }
    }

    public void SetPlay()
    {
        if(Time.timeScale == 1)
        {
            Time.timeScale = 0;
        }
        else if(Time.timeScale == 0)
        {
            Time.timeScale = 1;
        }
    }
    public void EndGame()
    {
        Application.Quit();
    }

    IEnumerator FadeIn()
    {
        float alpha = 1;
        while(0 <= alpha)
        {
            alpha -= 0.01f;
            yield return new WaitForSeconds(0.01f);
            fadeIn.color = new Color(0, 0, 0, alpha);
        }
    }
    IEnumerator FadeOut(string scene)
    {
        float alpha = 0;
        while(alpha < 1f)
        {
            alpha += 0.01f;
            yield return new WaitForSeconds(0.01f);
            fadeOut.color = new Color(0, 0, 0, alpha);
            if(alpha >= 1f)
            {
                Application.LoadLevel(scene);
            }
        }
    }
    int cnt = 0;
    IEnumerator StageControll(int num)
    {
        yield return new WaitForSeconds(0f);
        string tmp = "Stage " + Convert.ToString(num);

        for(int i = 0; i <= tmp.Length; i++)
        {
            stage_UI.text = tmp.Substring(0, i);

            yield return new WaitForSeconds(0.2f);
        }

        while(cnt < 4)
        {
            yield return new WaitForSeconds(0.4f);
            stage_UI.color = new Color(0, 0, 0, 0);
            yield return new WaitForSeconds(0.4f);
            stage_UI.color = new Color(0, 0, 0, 1);

            cnt++;
        }

        text_UI.SetActive(false);
    }

    IEnumerator flashText()
    {
        while(true)
        {
            high_S.color = new Color(1, 1, 1, 0);
            yield return new WaitForSeconds(0.3f);
            high_S.color = new Color(1, 1, 1, 1);
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator ForDeadFadeOut(string scene)
    {
        player.isDie = false;
        if(loading_Scene.name == "MainGameStage2")
            boss.bossIsDead = false;
        float alpha = 0;
        float time = 1;
        while(alpha < 1f)
        {
            alpha += 0.01f;
            time -= 0.01f;
            yield return new WaitForSeconds(0.01f);
            Time.timeScale = time;
            fadeOut.color = new Color(0, 0, 0, alpha);
            if(time <= 0.01f)
            {
                Application.LoadLevel(scene);
                Time.timeScale = 1f;
            }
        }
    }
}

