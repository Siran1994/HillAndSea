using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeadHPPanel : MonoBehaviour
{    
    public Text LvAndName;
    public Image HPProgress;
    public Image HeadPortrait;


    private void Start()
    {
        this.gameObject.SetActive(false);
    }
    public void InitData(int lv, string name,Sprite sprite)
    {
        LvAndName.text = string.Format("{0} {1}", lv, name);
        HeadPortrait.sprite = sprite;
    }
   
    public void ShowEnemyInfo(float hp)
    {
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);
        if (hp<=0)
        {
            gameObject.SetActive(false);
            return;
        }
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
