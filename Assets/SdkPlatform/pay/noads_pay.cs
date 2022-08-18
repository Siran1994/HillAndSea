using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class noads_pay : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            this.gameObject.active = false;
        }
        print("==haspaynoad==" + haspaynoad);
        PayManager._instance.noad_bind_object.Add(this.gameObject, 1);
    }

    public void Pay()
    {
        PayManager._instance.pay(0, 2.99f, "Remove advertising", delegate {
           
            PlayerPrefs.SetInt("pay_noad", 1);
            PayManager._instance.noadSuccess();
        });
    }
}
