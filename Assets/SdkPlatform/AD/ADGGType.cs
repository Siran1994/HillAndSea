using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ADGGType : MonoBehaviour
{
    // Start is called before the first frame update
    private void Awake()
    {
      
    }
    void Start()
    {
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     void OnEnable()
    {
      
        Invoke("iv",0.01f);
    }
    void iv()
    {
        if (ADManager._instance.ggtype == 0)
        {
            this.gameObject.SetActive(false);
        }
    }
}
