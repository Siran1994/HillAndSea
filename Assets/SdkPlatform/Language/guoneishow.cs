using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class guoneishow : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject loading; 
       
    static bool hasshow=false;
    void Start()
    {
        if (LanguageManager.getLanguageType()==1)
        {
            this.gameObject.SetActive(true);
            if (loading)
            {
                if (!hasshow)
                {
                    hasshow = true;
                    loading.SetActive(true);
                }
              
            }
          
        }
        else
        {
            this.gameObject.SetActive(false);
            if (loading)
            {
                loading.SetActive(false);
            }
        }
    }

}
