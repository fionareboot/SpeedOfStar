using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//추상 클래스
public abstract class Character : MonoBehaviour,ICharacter
{

    public int Hp
    {
        get
        {
            return hp;
        }
        set
        {
            hp = value;
            if (hp <= 0) Die();
        }
    }

    [SerializeField]
    private int hp;

    public int Speed { get => speed; set => speed = value; }

    [SerializeField]
    private int speed;

    // 추상 함수
    public abstract void Die();

    // 가상 함수
    public virtual void OnDamage(int damage)
    {
        Hp -= damage;
    }
}
