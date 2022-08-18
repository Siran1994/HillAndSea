using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YszcScripte : MonoBehaviour {

    void Start()
    {
        if (!ADManager._instance.isGuoNei)
        {
            this.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    public void clickMore()
    {
        ADManager._instance.yizc();
    }
}
