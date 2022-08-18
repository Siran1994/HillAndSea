using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InertEnable : MonoBehaviour
{
    public bool isdelay;
    static int intime = 0;
    private void OnEnable()
    {
      
        intime++;

        if (isdelay)
        {
            Invoke("iv", 0.01f);
            
        }
        else
        {
            iv();
        }
          
      


    }
    void iv()
    {
        print(this.gameObject.name + "==onenable" + intime);
        if (intime >= ADManager._instance.startAdtime)
        {
         
            ADManager._instance.showInsert();
         }
    }
}
