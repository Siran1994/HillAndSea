using UnityEngine;

public class MultPlay : MonoBehaviour
{
    public GameObject[] SkillCounts;
   
    public float interval = 0.3f;   

    private void OnEnable()
    {
        SkillCounts[0].SetActive(true);        
        if (LevelMgr.Instance.playerTable.monsterId == MonsterId.ÐþÎä && GameManager.Instance.PlayPanel.SkillName.text.Equals("³±Ï«Ðý»÷"))
        {
            if (isDes)
                return;
            TimeManager.Instance.DelayCallBack(5, delegate
             {
                 if (isDes)
                     return;
                 PlayerCtrl.Instance._animator.Play("Blend Tree");
             });
            if (isDes)
                return;
            var damageCheck = SkillCounts[0].GetComponent<SkillDamage>();
            for (int i = 0; i < 10; i++)
            {
                if (isDes)
                    return;
                TimeManager.Instance.DelayCallBack(i + 0.5f, delegate
                {
                    if (isDes)
                        return;
                    damageCheck.SkillDamageCheck(0.4f);
                });
            }
        }
        else
        {
            if (isDes)
                return;
            if (LevelMgr.Instance.playerTable.monsterId == MonsterId.ÐþÎä)
            {
                TimeManager.Instance.DelayCallBack(1, delegate
                {
                    if (isDes)
                        return;
                    PlayerCtrl.Instance._animator.Play("Blend Tree");
                });
            }           
            TimeManager.Instance.DelayCallBack(interval, delegate
            {
                if (isDes)
                    return;
                SkillCounts[1].SetActive(true);
                TimeManager.Instance.DelayCallBack(interval, delegate
                {
                    if (isDes)
                        return;
                    SkillCounts[2].SetActive(true);
                    TimeManager.Instance.DelayCallBack(6f, delegate
                    {
                        if (isDes)
                            return;
                        SkillCounts[0].SetActive(false);
                        SkillCounts[1].SetActive(false);
                        SkillCounts[2].SetActive(false);
                    });
                });
            });
        }
    }

    bool isDes = false;
    private void OnDestroy()
    {
        isDes = true;       
    }
}
