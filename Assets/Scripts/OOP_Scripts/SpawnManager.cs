using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Speed_Of_Star
{
    public class SpawnManager : MonoBehaviour
    {
        public GameObject[] spawn_Point;

        [SerializeField]
        
        private int index =Random.Range(0,5);

        private void Update()
        {
            
        }



    }
}