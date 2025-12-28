using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Speed_Of_Star
{
    public class Bullet : MonoBehaviour,IBullet
    {
        private float speed;
        private int damage;

        public float Speed
        {
            get
            {
                return speed;
            }
            set
            {
                speed = value;
            }
        }
        public int Damage
        {
            get
            {
                return damage;
            }
            set
            {
                damage = value;
            }
        }

        
    }
}