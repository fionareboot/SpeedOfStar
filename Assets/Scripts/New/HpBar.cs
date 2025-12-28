using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar : MonoBehaviour
{
    [SerializeField]
    private Character character;
   [SerializeField]
    Slider hp_Bar;

   
    void Update()
    {

        hp_Bar.value = character.Hp / 100f;
    }
}
