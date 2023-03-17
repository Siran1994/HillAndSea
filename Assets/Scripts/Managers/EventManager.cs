using DG.Tweening;
using System.Collections;
using UnityEngine;
/*****************************************
	 文件:   TrapsManager.cs
	 作者:   Siran
	 日期:   2021/6/25 17:56:44
	 功能:   Nothing
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class EventManager : MonoBehaviour
{
    public GameObject[] Eggs;
    public Sprite sprite;

    [Header("降落范围X")]
    public float RangX = 0.3f;
    [Header("降落高度Y")]
    public float RangY;
    [Header("降落范围Z")]
    public float RangZ = 0.3f;
    [Header("降落频率/s")]   
    public float rate;
    [Header("降落次数")]
    public float count;

    private void Start()
    {
        Messenger.AddListener("LvEvent", (int lv) => { LvEvent(lv); });
        Messenger.AddListener("EggComingEvent",delegate { EggComing(); });
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Messenger.Broadcast("BossComingEvent");
        }
    }
#endif

    #region 天降神蛋
    void EggComing()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            StartCoroutine(EggDown());           
            TipManager.Instance.ShowMissonTips("天降<color=#ffff00>神蛋</color>,吞噬可获得大量经验值!");
        });        
    }
    IEnumerator EggDown() //掉蛋
    {
        yield return new WaitForSeconds(1);
        GameObject obj = Instantiate(Eggs[Random.Range(0, Eggs.Length)], PlayerCtrl.Instance.transform.parent);
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), RangY, Random.Range(-RangZ, RangZ));
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 10, 2f);
        obj.transform.parent = PlayerCtrl.Instance.transform.parent.parent;
    }
    #endregion

    #region 特殊事件系统
    void LvEvent(int lv)//等级事件
    {
        ShowBossComing(lv);
        ShowEggComing(lv);
        ShowBossChallgePanel(lv);
        GameManager.Instance.gamePanel.lvTips.ShowLvTips(lv);
        GameManager.Instance.btnGroups.ReturnBigWorld();
        TaskSystem.Instance.LvTaskCheck(lv);
    }
    public void ShowBossComing(int lv)//巨龙来袭
    {
        if (lv == 6)
        {
            Messenger.Broadcast("BossComingEvent");
            ADManager._instance.onEvent("firstGragonAttack");
        }
    }
    public void ShowEggComing(int lv)//神蛋降临
    {
        if (lv == 16 || lv == 26 || lv == 36 || lv == 46 || lv == 56 || lv == 66 || lv == 76 || lv == 86 || lv == 96)
        {
            EggComing();
            ADManager._instance.onEvent("eggEventTrigger");
        }
    }
    public void ShowBossChallgePanel(int lv)//Boss挑战主动弹窗
    {
        SceneCtrl.Instance.GetSceneInfo().NextSceneDoor.SetActive(true);
        switch (lv)
        {
            case 11:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(0);
                    //新手引导部分
                    TimeManager.Instance.DelayCallBack(1f, delegate
                    {
                        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                            Messenger.Broadcast("EnterUserGuide", GameManager.Instance.BossFightPanel.EnterBtn, false);
                    });
                });
                break;
            case 21:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
    #endregion
}
