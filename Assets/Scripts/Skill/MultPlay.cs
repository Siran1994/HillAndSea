using System.Collections;
using UnityEngine;

public class MultPlay : MonoBehaviour
{
    public GameObject[] SkillCounts;
   
    public float interval = 0.3f;

    private void OnEnable()
    {
        SkillCounts[0].SetActive(true);
        TimeManager.DelayCallBack(interval, delegate
        {
            //if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä)
            //{
            //    PlayerCtrl.Instance._animator.Play("Atk_1");
            //}
            SkillCounts[1].SetActive(true);
            TimeManager.DelayCallBack(interval, delegate
            {
                //if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä)
                //{
                //    PlayerCtrl.Instance._animator.Play("Atk_1");
                //}
                SkillCounts[2].SetActive(true);
                TimeManager.DelayCallBack(2f, delegate
                {
                    if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä)
                    {
                        PlayerCtrl.Instance._animator.Play("Blend Tree");
                    }
                    SkillCounts[0].SetActive(false);
                    SkillCounts[1].SetActive(false);
                    SkillCounts[2].SetActive(false);
                });
            });
        });
    }    
}
