using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chinese_show : MonoBehaviour
{
    // Start is called before the first frame update
    public enum showType
    {
        chinese_show,
        english_show,
    }
    public showType chinaShow;
    void Start()
    {

        showorhide();
    }
    void OnEnable()
    {
        showorhide();
    }
    public void showorhide()
    {
        if (chinaShow == showType.chinese_show)
        {
            if (LanguageManager.getLanguageType() == 1)
            {
                this.gameObject.SetActive(true);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
        if (chinaShow == showType.english_show)
        {
            if (LanguageManager.getLanguageType() == 1)
            {
                this.gameObject.SetActive(false);
            }
            else
            {
                this.gameObject.SetActive(true);
            }
        }
    }



}
