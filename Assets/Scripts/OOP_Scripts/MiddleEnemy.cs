using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public class MiddleEnemy : Character
    {

        public MiddleEnemy instance;
        public GameObject[] SpawnPoint;
        public int maxIndex;
        public GameObject enemy;

        public void Awake()
        {
            instance = this;
            instance.Hp = 3;
            instance.Speed = 1f;
        }
        public void Movement()
        {
            
            this.transform.position += Vector3.down.normalized * Speed * Time.deltaTime;
        }


        public override void Die()
        {
            Destroy(this.gameObject);
            Debug.Log("중간 사이즈의 적이 뒤져버렸습니다");
        }

        private void Start()
        {
        }
        float time;
        void Update()
        {
            instance = this;
            StartCoroutine("Delay");
            time += Time.deltaTime;
          
            Movement();
            if(time > 1f)
            {
                Spawn();
                time = 0;
            }
          
        }

        public override void Spawn()
        {
            Instantiate(enemy, SpawnPoint[0].transform.position, SpawnPoint[0].transform.rotation);
        }
        public IEnumerator Delay()
        {
            yield return new WaitForSeconds(5f);
            //Destroy(this.gameObject);
            //Spawn();

        }
    }
}