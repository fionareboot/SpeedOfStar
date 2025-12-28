using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public interface IBullet
    {
        float Speed { get; set; }
        int Damage { get; set; }


    }
}