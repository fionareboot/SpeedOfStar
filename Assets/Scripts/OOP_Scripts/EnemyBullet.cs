using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public class EnemyBullet : Bullet
    {
        private string Target_Name;



        private void Awake()
        {

            Speed = 3f;
            Damage = 1;
        }

        private void Update()
        {
            this.transform.position += Vector3.down.normalized * Speed * Time.deltaTime;
        }

        public void Create(string target)
        {
            Target_Name = target;

            StartCoroutine("ObjDestroy");
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(Target_Name))
            {
                Player.instance.GetDamage(Damage);
               
                //MiddleEnemy chracter = collision.GetComponent<MiddleEnemy>();
                //chracter.GetDamage(Damage);
                //chracter.Hp -= Damage;
                Destroy(this.gameObject);
            }
        }

        IEnumerator ObjDestroy()
        {
            yield return new WaitForSeconds(5f);
            Destroy(this.gameObject);
        }
    }

}