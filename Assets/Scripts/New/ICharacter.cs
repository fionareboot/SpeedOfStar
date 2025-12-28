using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface ICharacter
{
    //프로퍼티
    int Hp { get; set; }
    int Speed { get; set; }

    void Die();

    void OnDamage(int damage);
}
