using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoreScript : MonoBehaviour
{

    // Use this for initialization
    void Start()
    {
        if (!ADManager._instance.isGuoNei)
        {
            this.gameObject.SetActive(false);
        }
        if (!ADManager._instance.hasMore)
        {
            this.gameObject.SetActive(false);
        }
        if (ADManager._instance.isApplication)
        {
            this.gameObject.SetActive(false);
        }
        
    }

    // Update is called once per frame
    public void clickMore()
    {
        ADManager._instance.more();
    }
}
