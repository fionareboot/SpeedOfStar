using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlimeEnemy : MonoBehaviour
{
    public int random;
    private int index;

    public int hp;
    public float speed;
    public int score;
    SpriteRenderer enemy_Sp_Ch;
    GameManager manager;
    GameObject gameManager;
    public bool itemActive;
    
  
    void Start()
    {
        score = 300;
        hp = 2;
        speed = 1f;
        enemy_Sp_Ch = GetComponent<SpriteRenderer>();
        gameManager = GameObject.Find("GameManager");
        manager = gameManager.GetComponent<GameManager>();
    }

    
    void Update()
    {
        Destroy(this.gameObject, 20f);
        index = Random.Range(0, 3);
        random = Random.Range(1,101);

        Movement();
        Die();
        if(random > 0 && random < 51)
        {
            
            itemActive = true;
        }
        else
        {
            itemActive = false;
        }
        //if(random > 32 && random < 62)
        //{
        //    lifeItemAct = true;
        //}    
        //else
        //{
        //    lifeItemAct = false;
        //}
        //if (random > 63 && random < 93)
        //{
        //    LALA_Act = true;
        //}
        //else
        //{
        //    LALA_Act = false;
        //}
    }
    
    void Movement()
    {
        switch (this.name)
        {

            case var _ when this.name.Contains("Down"):
                this.transform.position += Vector3.down.normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("Right"):
                this.transform.position += Vector3.right.normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("Left"):
                this.transform.position += Vector3.left.normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("R_D_Diagonal"):
                this.transform.position += (Vector3.right + Vector3.down).normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("L_D_Diagonal"):
                this.transform.position += (Vector3.left + Vector3.down).normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("R_U_Diagonal"):
                this.transform.position += (Vector3.up + Vector3.right).normalized * speed * Time.deltaTime;
                break;

            case var _ when this.name.Contains("L_U_Diagonal"):
                this.transform.position += (Vector3.up + Vector3.left).normalized * speed * Time.deltaTime;
                break;



        }
        
        //if (this.gameObject.name == "Down")
        //{
        //    this.transform.position += Vector3.down.normalized * speed * Time.deltaTime;
        //}
        //else if(this.gameObject.name=="Right")
        //{
        //    this.transform.position += Vector3.right.normalized * speed * Time.deltaTime;

        //}
        //else if(this.gameObject.name=="Left")
        //{
        //    this.transform.position += Vector3.left.normalized * speed * Time.deltaTime;
        //}
    }
    public void DamageSprite()
    {
        enemy_Sp_Ch.color = Color.red;
        StartCoroutine(CommonSprite());
    }
    public void Die()
    {
        if(hp<=0)
        {
            Instantiate(manager.die_Particle, this.transform.position, this.transform.rotation);
            manager.user_Score += score;

            
            if (itemActive==true)
            {
               
                Instantiate(manager.Items[index], this.transform.position, this.transform.rotation);
                
            }
            //if (lifeItemAct == true)
            //{
            //    Debug.Log("생성");
            //    Instantiate(manager.life_Item, this.transform.position, this.transform.rotation);

            //}
            //if (LALA_Act == true)
            //{
            //    Debug.Log("생성");
            //    Instantiate(manager.LALA_Item, this.transform.position, this.transform.rotation);

            //}
           
            Destroy(this.gameObject);
        }
    }
    IEnumerator CommonSprite()
    {
        yield return new WaitForSeconds(0.1f);
        enemy_Sp_Ch.color = Color.white;
    }

   
}
