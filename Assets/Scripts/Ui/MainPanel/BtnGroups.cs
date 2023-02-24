using UnityEngine;
using UnityEngine.UI;
using UniRx;
using System;
using Tangzx.ABSystem;

public class BtnGroups : MonoBehaviour
{
    public Button ExpUpBtn;//经验提升
    public Text expText;
    public Button EggCallBtn;//天降神蛋   
    public Button SetBtn;//设置按钮
    public Button ChallengeBtn;//Boss挑战
  
    public Button SkillSelectBtn;//技能选择  
    public Button HatchBtn;//孵蛋
    public Button BookBtn;//图鉴
    public Button BagBtn;//背包  

    public Button GDSceneBtn;//神魔战场
    public Button SkySceneBtn;//天宫  

    public GameObject GDModeUi;

    int totalTime = 180;

    void Init()
    {      
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) => 
        {           
            gameObject.SetActive(!isGDMode);
            GDModeUi.SetActive(isGDMode);
            TaskSystem.Instance.taskTips.gameObject.SetActive(!isGDMode);
        });
        #endregion
       
        Messenger.AddListener("BigUpSuccess", delegate { UICanvasControllerInput.Instance.SkillBtn.enabled = true; SkillSelectBtn.gameObject.SetActive(true); });
        //解锁孵化和背包系统
        Messenger.AddListener("EnableHatchSystemAndBagSystem", delegate
         {
             GameManager.Instance.propSelectPanel.GetComponent<Image>().enabled = false;
             HatchBtn.gameObject.SetActive(true);
             BagBtn.gameObject.SetActive(true);
             PlayerPrefs.SetInt("EnableHatchSystemAndBagSystem", 1);
             //新手引导部分
             TimeManager.Instance.DelayCallBack(0.5f, delegate
             {
                 if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                     Messenger.Broadcast("EnterUserGuide", HatchBtn, false);
             });   
             
         });
        //解锁图鉴系统
        Messenger.AddListener("EnableBookSystem",delegate 
        {
            BookBtn.gameObject.SetActive(true);
            PlayerPrefs.SetInt("EnableBookSystem", 1);
            //新手引导部分
            TimeManager.Instance.DelayCallBack(0.5f, delegate
            {
                if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                    Messenger.Broadcast("EnterUserGuide", BookBtn, false);
            });
        });

        //技能检测
        if (DataManager.Instance.playerTable.lv >= 10 && DataManager.Instance.playerTable.stateType != StateType.幼兽)
            SkillSelectBtn.gameObject.SetActive(true);
        else
            SkillSelectBtn.gameObject.SetActive(false);

        if (PlayerPrefs.GetInt("EnableHatchSystemAndBagSystem", 0) == 0)
        {
            HatchBtn.gameObject.SetActive(false);
            BagBtn.gameObject.SetActive(false);
        }
        else
        {
            HatchBtn.gameObject.SetActive(true);
            BagBtn.gameObject.SetActive(true);
        }           

        if (PlayerPrefs.GetInt("EnableBookSystem", 0) == 0)
            BookBtn.gameObject.SetActive(false);
        else
            BookBtn.gameObject.SetActive(true);
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 1)
        {
            HatchBtn.gameObject.SetActive(true);
            BagBtn.gameObject.SetActive(true);
            BookBtn.gameObject.SetActive(true);
        }
        ReturnBigWorld();
    }
    //临时需求
    public void ReturnBigWorld()
    {
        if (DataManager.Instance.playerTable.lv >= 55)
            GDSceneBtn.gameObject.SetActive(true);
        else
            GDSceneBtn.gameObject.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 60)
            SkySceneBtn.gameObject.SetActive(true);
        else
            SkySceneBtn.gameObject.SetActive(false);
    }

    void Start()
    {
        Init();
        SetBtn.onClick.AddListener(delegate //设置按钮
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });
        ChallengeBtn.onClick.AddListener(delegate//Boss挑战
        {
            MusicManager.Instance.PlaySound(12);           
            PlayerCtrl.Instance.isGod = true;
        });
        SkillSelectBtn.onClick.AddListener(delegate//技能选择
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.SkillselectPanel.SetActive(true);
            PlayerCtrl.Instance.isGod = true;
        });        
        ExpUpBtn.onClick.AddListener(delegate//经验提升
        {
            if (ADManager._instance.isNotTapTap)
            {
                GameManager.Instance._Popup.ShowPopup("经验提升", "是否观看视频获得经验迅速提升?", delegate
                {
                    ExpDoubleVideo();
                });
            }
            else
            {
                ExpDoubleVideo();
            }
        });       
        EggCallBtn.onClick.AddListener(delegate // 天降神蛋按钮
        {
            if (ADManager._instance.isNotTapTap)
            {
                GameManager.Instance._Popup.ShowPopup("天降神蛋", "召唤神蛋, 吞噬可获得大量经验!", delegate
                {
                    EggFallVideo();
                });
            }
            else
            {
                EggFallVideo();
            }
        });
        HatchBtn.onClick.AddListener(delegate //孵蛋
        {
            MusicManager.Instance.PlaySound(12);           
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.hatchPanel.gameObject.SetActive(true);
        });      
        BookBtn.onClick.AddListener(delegate  //图鉴
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.bookPanel.gameObject.SetActive(true);
        });        
        BagBtn.onClick.AddListener(delegate //背包
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.bagPanel.gameObject.SetActive(true);
        });
        GDSceneBtn.onClick.AddListener(delegate//神魔战场
        {           
            MusicManager.Instance.PlaySound(12);
            GDSceneBtn.enabled = false;
            Messenger.Broadcast("EnterGDScene");
            TimeManager.Instance.DelayCallBack(1,delegate
            {
                AssetBundleManager.Instance.CreatePrefab("Effects.开始传送", (GameObject go) =>
                {
                    go.transform.position = PlayerCtrl.Instance.PlayerModel.transform.position;
                    Destroy(go, 3f);
                });
                GDSceneBtn.enabled = true;
            });
        });
        SkySceneBtn.onClick.AddListener(delegate//天宫
        {
            MusicManager.Instance.PlaySound(12);
            SkySceneBtn.enabled = false;
            Messenger.Broadcast("EnterSkyScene");
            TimeManager.Instance.DelayCallBack(1, delegate
            {
                AssetBundleManager.Instance.CreatePrefab("Effects.开始传送", (GameObject go) =>
                {
                    go.transform.position = PlayerCtrl.Instance.PlayerModel.transform.position;
                    Destroy(go, 3f);
                });
                SkySceneBtn.enabled = true;
            });
        });
    }
    // 看视频，获得经验提升
    public void ExpDoubleVideo()
    {
        PlayerCtrl.Instance.isGod = true;
        VideoManager.getInstance().showVideo(() =>
        {
            ExpUpBtn.enabled = false;
            PlayerCtrl.Instance.isGod = false;
            GameManager.Instance.ShowMissonTips("3分钟内,击败怪物将大幅提升经验值!");
            GamePanel.rate = DataManager.Instance.otherSetting.ExpRate;
            IDisposable intervalDisposable =  Observable.Interval(TimeSpan.FromSeconds(1))
            .Subscribe(_ =>
            {
                totalTime -= 1;
                expText.text = totalTime + "s";
                if (totalTime <= 0)
                    totalTime = 0;
            });
            TimeManager.Instance.DelayCallBack(180, delegate
            {
                GamePanel.rate = 1;
                ExpUpBtn.enabled = true;
                expText.text = "经验提升";
                totalTime = 180;
                intervalDisposable.Dispose();
            });
        });
    }
    // 看视频，天降神蛋
    private void EggFallVideo()
    {
        PlayerCtrl.Instance.isGod = true;
        VideoManager.getInstance().showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            EggCallBtn.enabled = false;           
            Messenger.Broadcast("EggComingEvent");
            TimeManager.Instance.DelayCallBack(10, delegate
            {
                EggCallBtn.enabled = true;
            });
        });
    }
}
