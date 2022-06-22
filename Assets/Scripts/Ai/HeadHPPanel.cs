using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeadHPPanel : MonoBehaviour
{    
    public Text LvAndName;
    public Image HPProgress;

    public void InitData(int lv, string name)
    {
        LvAndName.text = string.Format("LV{0} {1}", lv, name);        
    }
   
    public void ShowEnemyInfo(float hp)
    {
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);
        HPProgress.fillAmount = hp;
    }   
    
    private void HideHeadPanel()
    {
        gameObject.SetActive(false);
    }   
   
    void Update()
    {
        transform.rotation=Camera.main.transform.rotation;
    }
   
}
