using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TranslateObject : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        LanguageManager._instance.changeTextPart(this.gameObject);

#if UNITY_EDITOR
       FileManager.partText(this.gameObject);

#endif
    }
    private void OnEnable()
    {
      
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
