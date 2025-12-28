using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{


    public class EnemyGun : MonoBehaviour
    {
        public string target;
        public EnemyBullet bullet_Prefabs;

        [SerializeField]
        private float interval;

        float accumTime;

        void Update()
        {
            accumTime += Time.deltaTime;


            if (accumTime > interval)
            {
                Fire();
                accumTime = 0;
            }

        }

        public void Fire()
        {
            EnemyBullet bul = Instantiate(bullet_Prefabs, this.transform.position, this.transform.rotation);
            bul.Create(target);


        }
    }
}
