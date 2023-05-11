using DG.Tweening;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;
    public GameObject[] Eggs;
    public Sprite sprite;
    [Header("降落范围X")]
    public float RangX = 0.3f;
    [Header("降落高度Y")]
    public float RangY;
    [Header("降落范围Z")]
    public float RangZ = 0.3f; 

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        Messenger.AddListener("LvEvent", (int lv) => { LvEvent(lv); });
        Messenger.AddListener("EggComingEvent", delegate { EggComing(); });       
    }   
   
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

        var go = Eggs[Random.Range(0, Eggs.Length)];
        GameObject obj = Instantiate(go, PlayerCtrl.Instance.transform.parent);
        obj.name = go.name;
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), RangY, Random.Range(-RangZ, RangZ));
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 10, 2f);
        obj.transform.parent = PlayerCtrl.Instance.transform.parent.parent;
    }
    #endregion

    #region 特殊事件系统   

    void LvEvent(int lv)//等级事件
    {
        ShowBossComing(lv);//巨龙来袭
        ShowEggComing(lv);//神蛋降临
        ShowBossChallgePanel(lv);//Boss挑战
        GameManager.Instance.gamePanel.lvTips.ShowLvTips(lv);//等级事件UI提示
        GameManager.Instance.btnGroups.CheckGDAndSky(lv);
        TaskSystem.Instance.LvTaskCheck(lv);//等级任务刷新       
    }
    public void ShowBossComing(int lv)//巨龙来袭
    {
        if (lv == 6)
        {
            Messenger.Broadcast("BossComingEvent");
            ADManager._instance.onEvent("firstGragonAttack");
        }
        if (lv == 14)
            Messenger.Broadcast("FogComing");
        if (lv == 24)
            Messenger.Broadcast("SandStormComing");
        if (lv == 33)
            Messenger.Broadcast("StoneRainComing");
        if (lv == 37)
            Messenger.Broadcast("MagamFallComing");
        if (lv == 67)
            Messenger.Broadcast("SkyHitComing");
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
        switch (lv)
        {
            case 11:
                TimeManager.Instance.DelayCallBack(8f, delegate
                {
                    if (LevelMgr.Instance.isBossRoom == false)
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
                TimeManager.Instance.DelayCallBack(8f, delegate
                {
                    if (LevelMgr.Instance.isBossRoom == false)
                        GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:
                TimeManager.Instance.DelayCallBack(8f, delegate
                {
                    if (LevelMgr.Instance.isBossRoom == false)
                        GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:
                TimeManager.Instance.DelayCallBack(8f, delegate
                {
                    if (LevelMgr.Instance.isBossRoom == false)
                        GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:
                TimeManager.Instance.DelayCallBack(8f, delegate
                {
                    if (LevelMgr.Instance.isBossRoom == false)
                        GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
    #endregion
}
