using System.Collections;
using UnityEngine;

public class MultPlay : MonoBehaviour
{
    public GameObject[] SkillCounts;
   
    public float interval = 0.3f;

    private void OnEnable()
    {
        SkillCounts[0].SetActive(true);
        if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä)
        {

            TimeManager.DelayCallBack(6, delegate
             {
                 PlayerCtrl.Instance._animator.Play("Blend Tree");
             });

            var damageCheck = SkillCounts[0].GetComponent<SkillDamage>();
            for (int i = 0; i < 6; i++)
            {
                TimeManager.DelayCallBack(i + 0.8f, delegate
                {
                    damageCheck.SkillDamageCheck(5);
                });
            }
        }
        else
        {
            TimeManager.DelayCallBack(interval, delegate
            {
                SkillCounts[1].SetActive(true);
                TimeManager.DelayCallBack(interval, delegate
                {
                    SkillCounts[2].SetActive(true);
                    TimeManager.DelayCallBack(2f, delegate
                    {                       
                        SkillCounts[0].SetActive(false);
                        SkillCounts[1].SetActive(false);
                        SkillCounts[2].SetActive(false);
                    });
                });
            });
        }
    }    
}
