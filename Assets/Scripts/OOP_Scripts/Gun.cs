using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public class Gun : MonoBehaviour
    {

        public string target;
        public PrimaryBullet bullet_Prefabs;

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
            PrimaryBullet bul = Instantiate(bullet_Prefabs, this.transform.position, this.transform.rotation);
            bul.Create(target);
            

        }
    }
}