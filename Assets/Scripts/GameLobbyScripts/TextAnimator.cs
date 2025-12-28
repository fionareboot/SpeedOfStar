using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextAnimator : MonoBehaviour
{
    public List<Animator> text_Ani;
    // Start is called before the first frame update
    void Start()
    {
       

        StartCoroutine("OneByOne");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator OneByOne()
    {
        while(true)
        {
            for (int i = 0; i <= 13; i++)
            {
                text_Ani[i].SetTrigger("DoAnimation");
                yield return new WaitForSeconds(0.15f);
            }
        }
    }
}
