using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bingOtherNoadBtn : MonoBehaviour {

	// Use this for initialization
	void Start () {

        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            this.gameObject.active = false;
        }
        print("==haspaynoad=="+ haspaynoad);

        PayManager._instance.noad_bind_object.Add(this.gameObject,1);
    }

    //private void OnEnable()
    //{

    //}



}
