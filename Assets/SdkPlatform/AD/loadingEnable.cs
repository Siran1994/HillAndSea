using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class loadingEnable : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Invoke("dispear", 2.0f);
    }
    void dispear()
    {
        this.gameObject.SetActive(false);
    }
  
}
