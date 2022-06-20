using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeadHPPanel : MonoBehaviour
{    
    public Text text;
    public Sprite redBg;
    public Sprite blueBg;
    public Text timeText;
    public Image countImg;
    private EnemyAi currentEnemyAI;
    private float width;
    public Text state;
    
    private void Awake()
    {
        width = transform.GetChild(0).Find("value").GetComponent<RectTransform>().rect.width;       
    }
    public void UpdateHeadPanel(EnemyAi enemyAI,bool isDeley=true)
    {
        //if (enemyAI.GetComponent<BossAI>()) if (enemyAI.GetComponent<BossAI>().bossState == AIState.Die) return;
        CancelInvoke("HideHeadPanel");
        if (isDeley)
        {
            Invoke("HideHeadPanel", 3f);
        }
        gameObject.SetActive(true);
        text.text = string.Format("LV{0} {1}", enemyAI.lv,enemyAI.aiName);
        float hp=width*((float)enemyAI.hp/(float)enemyAI.maxHp);
        transform.GetChild(0).Find("value").GetComponent<RectTransform>().sizeDelta = new Vector2(hp,transform.GetChild(0).Find("value").GetComponent<RectTransform>().rect.height);
        currentEnemyAI = enemyAI;
    }
    //public void UpdateHeadPanel(MountAI mountAI)
    //{       
    //    text.text = string.Format("LV{0} {1}", mountAI.lv, mountAI.aiName);
    //    float hp = width * ((float)mountAI.hp / (float)mountAI.maxHp);
    //    transform.GetChild(0).Find("value").GetComponent<RectTransform>().sizeDelta = new Vector2(hp, transform.GetChild(0).Find("value").GetComponent<RectTransform>().rect.height);
    //}
    public void DeleyHide()
    {
        if (currentEnemyAI.AIState == AIState.Die) return;
        //if (currentEnemyAI.GetComponent<BossAI>()) if (currentEnemyAI.GetComponent<BossAI>().bossState == AIState.Die) return;
        CancelInvoke("HideHeadPanel");
        Invoke("HideHeadPanel", 3f);
    }
    private void HideHeadPanel()
    {
        gameObject.SetActive(false);
    }
    public void ShowResetTimeCount()
    {
        CancelInvoke("HideHeadPanel");
        if (currentEnemyAI == null) return; 
        transform.GetChild(1).gameObject.SetActive(true);
        transform.GetChild(0).gameObject.SetActive(false);
        timeText.text = currentEnemyAI.resetTime + " �������";
        state.text="����...";
        countImg.fillAmount = 1;
        currentEnemyAI.dieTime = currentEnemyAI.resetTime;
        StartCoroutine(ResetTime());
        
    }
    public void ResetPanel()
    {
        transform.GetChild(1).gameObject.SetActive(false);
        transform.GetChild(0).gameObject.SetActive(true);
        gameObject.SetActive(false);
        StopCoroutine(ResetTime());
    }
    void Update()
    {
        transform.rotation=Camera.main.transform.rotation;
    }
    IEnumerator ResetTime()
    {
        while (currentEnemyAI.dieTime>0)
        {
            yield return new WaitForSeconds(1);
            countImg.fillAmount = (float)currentEnemyAI.dieTime / (float)currentEnemyAI.resetTime;
            currentEnemyAI.dieTime--;
            timeText.text = (currentEnemyAI.dieTime) + " �������";
        }
        
    }
}
