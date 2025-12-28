using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public abstract class Character : MonoBehaviour,ICharacter
    {
        [Range(1f,10f)]
        [SerializeField]
        private int hp;
        [Range(1f, 10f)]
        [SerializeField]
        private float speed;

        public int Hp 
        {
            get
            {
                return hp;
            }
            set
            {
                hp = value;
                if(hp<=0)
                {
                    Die();
                   
                }
            }
        }
        public float Speed
        {
            get => speed; set => speed = value;
        }

        public abstract void Die();
        public abstract void Spawn();
        public virtual void GetDamage(int damage)
        {
            Hp = Hp - damage;
        }
    
    }
}