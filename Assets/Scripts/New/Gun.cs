using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shooting
{

    public class Gun : MonoBehaviour
    {
        public string target;
        public Bullet bullet_Prefabs;
        
        [SerializeField]
        private float interval;

        float accumTime;

        void Update()
        {
            accumTime += Time.deltaTime;

            if(accumTime > interval)
            {
                Fire();
                accumTime = 0;
            }
            
        }

        public void Fire( )
        {
            Bullet bul = Instantiate(bullet_Prefabs, this.transform.position,this.transform.rotation);
            bul.Create(target);
        }
      
    }
}
