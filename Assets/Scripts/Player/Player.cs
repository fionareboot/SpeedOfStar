using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    Animator player_Ani;
    GameManager game_Manager;
    GameObject game_Manager_Obj;

    public bool isRespawn;

    public GameObject bomb_Plane;
    public Transform bomb_Plane_Pos;

    public int life;
    public int hp;
    public float speed;
    public int bomb;

    bool isUp = false;
    bool isDown = false;
    bool isRight = false;
    bool isLeft = false;
    public bool isDie;
    float x;
    float y;

    private void Awake()
    {
        game_Manager_Obj = GameObject.Find("GameManager");
        game_Manager = game_Manager_Obj.GetComponent<GameManager>();

        player_Ani = GetComponent<Animator>();
    }

    void Start()
    {
        bomb = 0;
        life = 3;
        hp = 1;
        speed = 5f;
        isDie = false;
    }

    void Update()
    {
        Die();
        Movement();
        PlayerAnimation();
        ActiveBomb();

        if(isRespawn == true)
        {
            RespawnActivate();
        }
    }

    void OnEnable()
    {
        StartCoroutine(delay());
    }
    void RespawnActivate()
    {
        PowerOverWhelming();
    }
    IEnumerator delay()
    {
        yield return new WaitForSeconds(3f);
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        sprite.color = new Color(1, 1, 1, 1f);
        isRespawn = false;
    }
    void PowerOverWhelming()
    {
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        sprite.color = new Color(1, 1, 1, 0.5f);
    }

    void Movement()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");

        if(isLeft && x < 0 || isRight && x > 0)
            x = 0;
        if(isDown && y < 0 || isUp && y > 0)
            y = 0;

        this.transform.position += new Vector3(x, y, 0).normalized * speed * Time.deltaTime;
    }

    void PlayerAnimation()
    {
        if(Input.GetButtonDown("Horizontal") ||
           Input.GetButtonUp("Horizontal"))
        {
            player_Ani.SetInteger("GetInputX", (int)x);
        }

        else if(Input.GetButtonDown("Vertical") ||
          Input.GetButtonUp("Vertical"))
        {
            player_Ani.SetInteger("GetInputY", (int)y);
        }
    }
    void ActiveBomb()
    {
        if(Input.GetKeyDown(KeyCode.Z) && (bomb < 4 && bomb > 0))
        {
            Instantiate(bomb_Plane, bomb_Plane_Pos.position, bomb_Plane_Pos.rotation);
            bomb--;

            StartCoroutine("BombTime");
        }
    }
    void Die()
    {
        if(hp <= 0)
        {
            Instantiate(game_Manager.die_Particle, this.transform.position, this.transform.rotation);
            isRespawn = true;
            game_Manager.gun_Item_Active = false;
            for(int i = 0; i <= 2; i++)
            {
                game_Manager.gun[i].SetActive(true);
            }
            for(int i = 0; i <= 1; i++)
            {
                game_Manager.LALA[i].SetActive(false);
            }
            game_Manager.LifeUI();
            life--;
            if(life == 0)
            {
                isDie = true;
                Destroy(this.gameObject);
            }
        }
    }

    IEnumerator BombTime()
    {
        yield return new WaitForSeconds(2f);
        GameObject[] Enemy = GameObject.FindGameObjectsWithTag("Enemy");
        for(int i = 0; i < Enemy.Length; i++)
        {
            SlimeEnemy enemy = Enemy[i].GetComponent<SlimeEnemy>();
            enemy.hp -= 100;
        }
        GameObject[] EnemyBul = GameObject.FindGameObjectsWithTag("EnemyBullet");
        for(int i = 0; i < EnemyBul.Length; i++)
        {
            Destroy(EnemyBul[i]);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Enemy") || col.gameObject.CompareTag("Boss"))
        {
            game_Manager.gun_Item_Active = false;
            for(int i = 0; i <= 2; i++)
            {
                game_Manager.gun[i].SetActive(true);
            }
            for(int i = 0; i <= 1; i++)
            {
                game_Manager.LALA[i].SetActive(false);
            }
            if(isRespawn == true)
            {
                return;
            }
            hp--;
            isRespawn = true;
            Instantiate(game_Manager.die_Particle, this.transform.position, this.transform.rotation);
            if(hp <= 0)
            {
                game_Manager.LifeUI();
                life--;
            }

            if(life == 0)
            {
                isDie = true;
                Destroy(this.gameObject);
            }
        }
        if(col.gameObject.CompareTag("Wall"))
        {
            switch(col.gameObject.name)
            {
                case "Up":
                    isUp = true;
                    break;
                case "Down":
                    isDown = true;
                    break;
                case "Left":
                    isLeft = true;
                    break;
                case "Right":
                    isRight = true;
                    break;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Wall"))
        {
            switch(col.gameObject.name)
            {
                case "Up":
                    isUp = false;
                    break;
                case "Down":
                    isDown = false;
                    break;
                case "Left":
                    isLeft = false;
                    break;
                case "Right":
                    isRight = false;
                    break;
            }
        }
    }
}
