using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudArray : MonoBehaviour
{
    public List<GameObject> clouds = new List<GameObject>();
    float clouds_speed;

    void Update()
    {
        for(int i =0; i<clouds.Count; i++)
        {
            clouds_speed = Random.Range(1f, 10f);
            clouds[i].transform.position += clouds[i].transform.right * clouds_speed *Time.deltaTime;

            if(clouds[i].transform.position.x>10f)
            {
                clouds[i].transform.position = new Vector3(Random.Range(-12f,-20f),Random.Range(-3f,3f), 0); 
            }
        }
    }
}
