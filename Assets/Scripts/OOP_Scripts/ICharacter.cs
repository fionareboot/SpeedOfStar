using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public interface ICharacter
    {
        
        int Hp { get; set; }
        float Speed { get; set; }

        void GetDamage(int damage);
        void Die();
        void Spawn();
    }
}
