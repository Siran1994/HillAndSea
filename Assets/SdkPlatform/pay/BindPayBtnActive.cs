using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BindPayBtnActive : MonoBehaviour
{
  

    private void OnEnable()
    {

        
        if (PayManager._instance)
        {
            int haspaynoad = PlayerPrefs.GetInt("pay_noad");
            if (haspaynoad == 1)
            {
                return;
            }
            PayManager._instance.showRemoveAdBt();
        }
        else
        {
            Invoke("iv",0.01f);
        }
      
    }
    void iv()
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            return;
        }
        PayManager._instance.showRemoveAdBt();
    }
    private void OnDisable()
    {
        if (PayManager._instance)
        {
            PayManager._instance.adbtn.SetActive(false);
        }
       
    }
}
