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
            SkillCounts[1].SetActive(true);
            TimeManager.DelayCallBack(interval, delegate
            {
                SkillCounts[2].SetActive(true);
                TimeManager.DelayCallBack(0.5f, delegate
                {
                    SkillCounts[0].SetActive(false);
                    SkillCounts[1].SetActive(false);
                    SkillCounts[2].SetActive(false);
                });
            });
        });
    }    
}
