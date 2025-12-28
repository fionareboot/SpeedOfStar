using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingBossMovement : MonoBehaviour
{
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        this.transform.position += new Vector3(Mathf.Sin(Time.time) * 2f*Time.deltaTime, Mathf.Cos(Time.time)*2f*Time.deltaTime, 0);

    }
}
