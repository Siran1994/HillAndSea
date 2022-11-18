using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class GDModeUi : MonoBehaviour
{
    public static GDModeUi Instance;

    public Button ExitModeBtn;//退出GD模式
    public GameObject MiniMap;

    [Header("玩家属性")]
    public Image HeadProtrait;
    public Image hpProgress;
    public Text hpText;
    [Header("属性成长")]
    public Text AtkUpLv;
    public Text HpUpLv;    
    public Text DefUpLv;
    [Header("击杀信息")]
    public Transform KillInfoBar;
   public GameObject KillInfoPre;
    [Header("玩家击杀")]
    public Transform KillBar;
    public Image MonsterAIcon;
    public Image MonsterBIcon;
    public Image[] images;
    [Header("提示框")]
    public Transform TipBar;
    public Text Tips;
    [Header("淘汰和剩余")]
    public Text SurplusCountText;//剩余怪物数量
    public Text WeedOutCountText;//淘汰怪物数量   
    [Header("计时器")]
    public Text Timer;
    //新手引导界面
    public GameObject UserGuidePanel;

    Coroutine inits;
    public int SurplusCount = 40;//剩余数
    public int WeedOutCount = 0;//淘汰数
    public static bool bossComing = false;
    public int atkLv = 0;
    public int hpLv = 0;
    public int defLv = 0;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        ExitModeBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance._Popup.ShowPopup("退出副本", "退出副本将不会保留当前数据,确定?", delegate 
            {
                Messenger.Broadcast("EnterGDMode", false);
                GameManager.Instance.isGodWarMode = false;
                LevelMgr.Instance.settingPanel.IsEnterGDMode();
                MiniMap.SetActive(false);
                gameObject.SetActive(false);
                SceneCtrl.Instance.ReturnBigScene();
                if (inits != null)
                    StopCoroutine(inits);
            },false);            
        });

        Messenger.AddListener("EnterGDMode", (bool isGDMode) => { UpdateGDModeData(isGDMode); });//进入吃鸡模式
        Messenger.AddListener("UpdatePlayerHp", () => { UpdatePlayerHp(); });//更新玩家血量 
        Messenger.AddListener("UpdateCountUi", (EnemyInfo Ai) =>
        {
            SurplusCount -= 1;
            WeedOutCount += 1;
            if (SurplusCount <= 1)
            {
                SurplusCount = 1;
                ShowTips("恭喜你在神魔战场中幸存下来!");
                TimeManager.DelayCallBack(2, delegate
                 {
                     Messenger.Broadcast("BossBorn");
                     bossComing = true;
                 });              
            }
            SurplusCountText.text = SurplusCount.ToString();
            WeedOutCountText.text = WeedOutCount.ToString();
            ShowKillInfo("你", Ai.aiName);
            ShowKillIcon(PlayerTable.Instance.headPortrait, Ai.headIcon);
        });
        Messenger.AddListener("ShowPropUp", (int index) => { ShowPropUp(index);});
    }

    void UpdateGDModeData(bool isGDMode)
    {
        if (isGDMode)
        {
            GDModeData.Instance.InitData();
            hpProgress.fillAmount = GDModeData.Instance.Hp / GDModeData.Instance.MaxHp;
            PlayerCtrl.Instance.isGod = false;
        }       
    }
    private void UpdatePlayerHp()//更新玩家血量
    {
        if (GameManager.Instance.isGodWarMode)
        {
            hpProgress.fillAmount = GDModeData.Instance.Hp / GDModeData.Instance.MaxHp;
            hpText.text = "<color=#ffffff><size=36>" + (int)GDModeData.Instance.Hp + "</size></color>" +
               "<color=#83b218>/" + GDModeData.Instance.MaxHp + "</color>";
        }       
    }
    void InitData()
    {
        GDModeData.Instance.InitData();
        SurplusCount = 40;
        WeedOutCount = 0;
        SurplusCountText.text = SurplusCount.ToString();
        WeedOutCountText.text = WeedOutCount.ToString();
        MiniMap.SetActive(true);
        bossComing = false;
        HeadProtrait.sprite = PlayerTable.Instance.headPortrait;
        hpProgress.fillAmount = GDModeData.Instance.Hp / GDModeData.Instance.MaxHp;
        hpText.text = "<color=#ffffff><size=36>" + (int)GDModeData.Instance.Hp + "</size></color>" +
               "<color=#83b218>/" + GDModeData.Instance.MaxHp + "</color>";
        atkLv = 0;
        hpLv = 0;
        defLv = 0;
        AtkUpLv.text = atkLv.ToString();
        HpUpLv.text = hpLv.ToString();
        DefUpLv.text = defLv.ToString();
    }

    private void OnEnable()
    {
        InitData();
        TimeManager.DelayCallBack(7f, delegate
        {
            if (GameManager.Instance.isGodWarMode)
                inits = StartCoroutine(UpdateInfo());
            else
            {
                if (inits != null)
                    StopCoroutine(inits);
            }
        });
        LevelMgr.Instance.settingPanel.IsEnterGDMode();
        TimeManager.DelayCallBack(4f, delegate
        {
            if (PlayerPrefs.GetInt("ShowGDGuide", 0) == 0)
            {
                PlayerCtrl.Instance.isGod = true;
                Instantiate(UserGuidePanel, transform);
                PlayerPrefs.SetInt("ShowGDGuide", 1);
            }
        });
    }
    
    IEnumerator UpdateInfo()//Ai击杀
    {
        yield return new WaitForSeconds(Random.Range(6, 8));

        SurplusCount -= 1;
        if (SurplusCount <= 1)
        {
            SurplusCount = 1;
            StopCoroutine(inits);            
        }
           
        SurplusCountText.text = SurplusCount.ToString();
        var TmpAiInfo1 = EnemyTable.Instance.GetEnemyInfo((EnemyType)Random.Range(21, 41));
        var TmpAiInfo2 = EnemyTable.Instance.GetEnemyInfo((EnemyType)Random.Range(21, 41));
        ShowKillInfo(TmpAiInfo1.aiName, TmpAiInfo2.aiName);  
        if (WeedOutCount >= 10 || WeedOutCount + SurplusCount <= 10)
            StopCoroutine(inits);
        else
            StartCoroutine(UpdateInfo());
    }
    public void ShowKillInfo(string killer, string beKiller)//击杀文字
    {       
        var go = Instantiate(KillInfoPre, KillInfoBar);
        var info = go.GetComponent<KillInfo>();
        info.texts[1].text = killer;
        info.texts[2].text = beKiller;
        TimeManager.DelayCallBack(4, delegate { info.Disapear(); });       
    }

    public void ShowKillIcon(Sprite killer, Sprite beKiller)//击杀头像
    {
        KillBar.gameObject.SetActive(true);
        for (int i = 0; i < images.Length-1; i++)
        {
            images[i].DOFade(1, 0.1f);           
        }
        images[4].DOFade(1, 0).SetDelay(0.5f);
        KillBar.localScale = Vector3.one * 1.3f;
        MonsterAIcon.sprite = killer;
        MonsterBIcon.sprite = beKiller;
        TimeManager.DelayCallBack(2.5f, delegate {
            for (int i = 0; i < images.Length; i++)
            {
                images[i].DOFade(0, 1f)
                .OnComplete(delegate { KillBar.gameObject.SetActive(false); });
            }          
        });
    }

    public void ShowTips(string tips)//提示信息
    {
        Tips.text = tips;
        TipBar.gameObject.SetActive(true);
        TipBar.localPosition = new Vector3(0, 130, 0);
        TipBar.DOLocalMoveY(300f, 2f)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                Tips.text = string.Empty;                
                TipBar.gameObject.SetActive(false);
            });
    }

    public void ShowPropUp(int index)//提示信息
    {
        switch (index)
        {
            case 0:
                atkLv += 1;
                AtkUpLv.text = atkLv.ToString();
                break;
            case 1:
                hpLv += 1;
                HpUpLv.text = hpLv.ToString();
                break;
            case 2:
                defLv += 1;
                DefUpLv.text = defLv.ToString();
                break;
        }
    }

    public void ShowWeedAndSurplusInfo()
    {

    }
}
