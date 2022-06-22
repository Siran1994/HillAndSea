using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeadHPPanel : MonoBehaviour
{    
    public Text LvAndName;
    public Image HPProgress;  
    EnemyAi currentEnemyAI;   
    
    public void UpdateHeadPanel(EnemyAi enemyAI,bool isDeley=true)
    {
        CancelInvoke("HideHeadPanel");
        if (isDeley)
        {
            Invoke("HideHeadPanel", 3f);
        }
        gameObject.SetActive(true);
        LvAndName.text = string.Format("LV{0} {1}", enemyAI.lv, enemyAI.aiName);
        float hp = ((float)enemyAI.hp / (float)enemyAI.maxHp);
        HPProgress.fillAmount = hp;
        currentEnemyAI = enemyAI;
    }
   
    public void DeleyHide()
    {
        if (currentEnemyAI.AIState == AIState.Die) return;        
        CancelInvoke("HideHeadPanel");
        Invoke("HideHeadPanel", 3f);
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
