using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TranslateObject_enable : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
       
    }
    private void OnEnable()
    {

      //  Invoke("changetext", 0.05f);

        changetext();
    }
    void changetext()
    {
        print(this.transform.GetComponent<Text>().text);
        LanguageManager._instance.changeTextPart(this.gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
