using UnityEngine;

public class MultPlay : MonoBehaviour
{
    public GameObject[] SkillCounts;
   
    public float interval = 0.3f;

    private void OnEnable()
    {
        SkillCounts[0].SetActive(true);

        Debug.Log(UICanvasControllerInput.Instance.SkillName.text);
        if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä && UICanvasControllerInput.Instance.SkillName.text.Equals("³±Ï«Ðý»÷"))
        {
            if (isDes)
                return;
            TimeManager.DelayCallBack(5, delegate
             {
                 if (isDes)
                     return;
                 PlayerCtrl.Instance._animator.Play("Blend Tree");
             });
            if (isDes)
                return;
            var damageCheck = SkillCounts[0].GetComponent<SkillDamage>();
            for (int i = 0; i < 6; i++)
            {
                if (isDes)
                    return;
                TimeManager.DelayCallBack(i + 0.8f, delegate
                {
                    if (isDes)
                        return;
                    damageCheck.SkillDamageCheck(0.5f);
                });
            }
        }
        else
        {
            if (isDes)
                return;
            if (PlayerTable.Instance.monsterId == MonsterId.ÐþÎä)
            {
                TimeManager.DelayCallBack(1, delegate
                {
                    if (isDes)
                        return;
                    PlayerCtrl.Instance._animator.Play("Blend Tree");
                });
            }           
            TimeManager.DelayCallBack(interval, delegate
            {
                if (isDes)
                    return;
                SkillCounts[1].SetActive(true);
                TimeManager.DelayCallBack(interval, delegate
                {
                    if (isDes)
                        return;
                    SkillCounts[2].SetActive(true);
                    TimeManager.DelayCallBack(2f, delegate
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
