using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace Speed_Of_Star
{
    public class Player : Character
    {
        public static Player instance;
        public GameObject spawn_Point1, spawn_Point2;
        public bool is_Die=false;
        void Awake()
        {
           
            if(instance != null)
            {
                Destroy(gameObject);
            }

            else
            {
                instance = this;
            }

            instance.Hp = 10;
            instance.Speed = 5f;

        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        
        void Update()
        {
          
            Movement();
            Spawn();

        }

        public override void Die()
        {
            Debug.Log("플레이어가 뒤져버렸습니다.");
            is_Die = true;
            Destroy(this.gameObject);
        }

        public override void GetDamage(int damage)
        {
            base.GetDamage(damage);
            Debug.Log("플레이어가 데미지를 받았습니다.");
        }
        public override void Spawn()
        {
           if(is_Die==true)
           {
                Instantiate(this.gameObject, spawn_Point1.transform.position, spawn_Point1.transform.rotation);
                this.transform.position += Vector3.Lerp(spawn_Point1.transform.position.normalized, spawn_Point2.transform.position.normalized, 0.1f * Time.deltaTime);
                is_Die = false;           
            }

        }
        public void Movement()
        {
            float pos_X = Input.GetAxis("Horizontal");
            float pos_Y = Input.GetAxis("Vertical");

            this.transform.position += new Vector3(pos_X, pos_Y, 0).normalized * Speed * Time.deltaTime;
        }
    }
}