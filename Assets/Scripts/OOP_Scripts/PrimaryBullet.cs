using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public class PrimaryBullet : Bullet
    {
     
        private string Target_Name;

       

        private void Awake()
        {
            
            Speed = 7f;
            Damage = 1;
        }

        private void Update()
        {
            this.transform.position += (this.transform.up).normalized * Speed * Time.deltaTime;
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
                MiddleEnemy character = collision.GetComponent<MiddleEnemy>();
               
               character.GetDamage(Damage);
              
               Destroy(this.gameObject);
            }
        }

        IEnumerator ObjDestroy()
        {
            yield return new WaitForSeconds(0.2f);
            Destroy(this.gameObject);
        }

    }
}
