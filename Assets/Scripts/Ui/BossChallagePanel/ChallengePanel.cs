using DG.Tweening;
using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class ChallengePanel : MonoBehaviour
{
    public Transform[] BossItems;

    public Button ScoBtn;//¾ÞÐ«
    public Button ApeBtn;//Ô³ºï  
    public Button DarBtn;//»ðÁú  
    public Button KunBtn;//¾Þöï
    public Button FoxBtn;//¾ÅÎ²

    public Text[] Timers;//¼ÆÊ±Æ÷   

    public GameObject BossPanel;
    public Text tip1, tip2;
    public Image BossImg;
    public Sprite[] BossIcons;

    public Button CloseBtn;
    public Button ReturnBtn;
    public Button EnterBtn;
    public void OpenChallengePanel()
    {
        //ADManager._instance.showInsertDelay(0.8f, 8);        
        BossPanel.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 10)
        {
            BossItems[0].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("ScoIsDead", 0) == 1)
            {
                BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(true);
                ScoBtn.enabled = false;               
                CheckTime(0, EnemyType.¾ÞÐ«);
            }
            else
            {
                BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(false);
                ScoBtn.enabled = true;               
            }                     
        }
        if (DataManager.Instance.playerTable.lv >= 20)
        {
            BossItems[1].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("ApeIsDead", 0) == 1)
            {
                BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(true);
                ApeBtn.enabled = false;               
                CheckTime(1, EnemyType.ÑªÔ³);
            }
            else
            {
                BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(false);
                ApeBtn.enabled = true;               
            }                 
        }
        if (DataManager.Instance.playerTable.lv >= 30)
        {
            BossItems[2].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("DarIsDead", 0) == 1)
            {
                BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(true);
                DarBtn.enabled = false;                
                CheckTime(2, EnemyType.»ðÁú);
            }
            else
            {
                BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(false);
                DarBtn.enabled = true;               
            }                
        }
        if (DataManager.Instance.playerTable.lv >= 40)
        {
            BossItems[3].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("KunIsDead", 0) == 1)
            {
                BossItems[3].GetChild(0).GetChild(1).gameObject.SetActive(true);
                KunBtn.enabled = false;               
                CheckTime(3, EnemyType.¾Þöï);
            }
            else
            {
                BossItems[3].GetChild(0).GetChild(1).gameObject.SetActive(false);
                KunBtn.enabled = true;                
            }                
        }
        if (DataManager.Instance.playerTable.lv >= 50)
        {
            BossItems[4].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("FoxIsDead", 0) == 1)
            {
                BossItems[4].GetChild(0).GetChild(1).gameObject.SetActive(true);
                FoxBtn.enabled = false;                
                CheckTime(4, EnemyType.¾ÅÎ²);
            }
            else
            {
                BossItems[4].GetChild(0).GetChild(1).gameObject.SetActive(false);
                FoxBtn.enabled = true;               
            }
        }
    }

    private void Start()
    {
        ScoBtn.onClick.AddListener(delegate 
        {
            ShowBossChallengePanel(0);
        });
        ApeBtn.onClick.AddListener(delegate
        {
            ShowBossChallengePanel(1);
        });      
        DarBtn.onClick.AddListener(delegate
        {
            ShowBossChallengePanel(2);
        });
        KunBtn.onClick.AddListener(delegate
        {
            ShowBossChallengePanel(3);
        });
        FoxBtn.onClick.AddListener(delegate
        {
            ShowBossChallengePanel(4);
        });
        ReturnBtn.onClick.AddListener(delegate 
        {
            BossPanel.SetActive(false);
            MusicManager.Instance.PlaySound(16);
        });
        CloseBtn.onClick.AddListener(delegate
        {
            BossPanel.SetActive(false);
            MusicManager.Instance.PlaySound(16);
        });
    }
    public void ShowBossChallengePanel(int index)
    {
         ADManager._instance.onEvent("firstBossChallengeGuidance");
        gameObject.SetActive(true);
        MusicManager.Instance.PlaySound(17);
        switch (index)
        {
            case 0:
                tip1.text = "ÍÆ¼öµÈ¼¶: 15";
                tip2.text = "ÊÇ·ñ½øÈë»Æ½ðÉ³Ä®,ÌôÕ½Ä§÷é¾ÞÐ«?";
                BossImg.sprite = BossIcons[0];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 10);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("firstClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾ÞÐ«);
                    EnterBtn.onClick.RemoveAllListeners();                                      
                });
                break;
            case 1:
                tip1.text = "ÍÆ¼öµÈ¼¶: 25";
                tip2.text = "ÊÇ·ñ½øÈë¿õÒ°É­ÁÖ,ÌôÕ½ÆëÌì¾ÞÔ³?";
                BossImg.sprite = BossIcons[1];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 11);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("secondClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.°×Ô³);
                    EnterBtn.onClick.RemoveAllListeners();                                        
                });
                break;
            case 2:
                tip1.text = "ÍÆ¼öµÈ¼¶: 35";
                tip2.text = "ÊÇ·ñ½øÈëÑ×ÈÈµØÓü,ÌôÕ½Á¶ÓüÄ§Áú?";
                BossImg.sprite = BossIcons[2];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 12);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("thirdClickBossChallenge");                  
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.»ðÁú);
                    EnterBtn.onClick.RemoveAllListeners();                                 
                });
                break;
            case 3:
                tip1.text = "ÍÆ¼öµÈ¼¶: 45";
                tip2.text = "ÊÇ·ñ½øÈëÎÞ¾¡´óº£,ÌôÕ½ÊÉÔÂ¾Þöï?";
                BossImg.sprite = BossIcons[3];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 13);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("fourthClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾Þöï);
                    EnterBtn.onClick.RemoveAllListeners();                                    
                });
                break;
            case 4:
                tip1.text = "ÍÆ¼öµÈ¼¶: 55";
                tip2.text = "ÊÇ·ñ½øÈëÇàÇðÖ®É½,ÌôÕ½Í¿É½¾ÅÎ²?";
                BossImg.sprite = BossIcons[4];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 13);
                EnterBtn.onClick.AddListener(delegate
                {                    
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾ÅÎ²ºü);
                    EnterBtn.onClick.RemoveAllListeners();                                
                });
                break;
        }        
    }

    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);       
    }
    private void OnDisable()
    {
        PlayerPrefs.SetInt("TimerType", 0);
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;       
    }
    private void OnDestroy()
    {
        PlayerPrefs.SetInt("TimerType", 0);       
    }
    void CheckTime(int index, EnemyType currentEnemyType)
    {
        if (PlayerPrefs.GetInt("TimerType", 0) == 0)
        {
            if (PlayerPrefs.GetInt(index + "BossTime") > 0)
            {
                StartTimer(currentEnemyType, PlayerPrefs.GetInt(index + "BossTime"));
            }
        }        
    }
    public void StartTimer(EnemyType currentEnemyType, int totalTime = 0, Action action = null)
    {      
        switch (currentEnemyType)
        {
            case EnemyType.¾ÞÐ«:
                if (totalTime == 0)
                    Timer(DataManager.Instance.otherSetting.ScoRefreshTime, 0, currentEnemyType);
                else
                    Timer(totalTime, 0, currentEnemyType);
                break;
            case EnemyType.ÑªÔ³:
                if (totalTime == 0)
                    Timer(DataManager.Instance.otherSetting.ApeRefreshTime, 1, currentEnemyType);
                else
                    Timer(totalTime, 1, currentEnemyType);
                break;
            case EnemyType.»ðÁú:
                if (totalTime == 0)
                    Timer(DataManager.Instance.otherSetting.DarRefreshTime, 2, currentEnemyType);
                else
                    Timer(totalTime, 2, currentEnemyType);
                break;
            case EnemyType.¾Þöï:
                if (totalTime == 0)
                    Timer(DataManager.Instance.otherSetting.KunRefreshTime, 3, currentEnemyType);
                else
                    Timer(totalTime, 3, currentEnemyType);
                break;
            case EnemyType.¾ÅÎ²:
                if (totalTime == 0)
                    Timer(DataManager.Instance.otherSetting.FoxRefreshTime, 4, currentEnemyType);
                else
                    Timer(totalTime, 4, currentEnemyType);
                break;
        }
    }   
    
    void Timer(int totalTime, int index, EnemyType currentEnemyType)
    {
        IDisposable intervalDisposable = 
            Observable.Interval(TimeSpan.FromSeconds(1))
                  .Subscribe(_ =>
                  {
                      totalTime -= 1;
                      PlayerPrefs.SetInt(index + "BossTime", totalTime);
                      Timers[index].text = MyTool.ToTimeFormat(totalTime);
                      Timers[index].gameObject.SetActive(true);
                      if (totalTime <= 0)
                      {
                          totalTime = 0;                         
                          switch (currentEnemyType)
                          {
                              case EnemyType.¾ÞÐ«:
                                  PlayerPrefs.SetInt("ScoIsDead", 0);
                                  BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(false);
                                  ScoBtn.enabled = true;                                 
                                  break;
                              case EnemyType.ÑªÔ³:
                                  PlayerPrefs.SetInt("ApeIsDead", 0);
                                  BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(false);
                                  ApeBtn.enabled = true;                                 
                                  break;
                              case EnemyType.»ðÁú:
                                  PlayerPrefs.SetInt("DarIsDead", 0);
                                  BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(false);
                                  DarBtn.enabled = true;                                  
                                  break;
                              case EnemyType.¾Þöï:
                                  PlayerPrefs.SetInt("KunIsDead", 0);
                                  BossItems[3].GetChild(0).GetChild(1).gameObject.SetActive(false);
                                  KunBtn.enabled = true;                                 
                                  break;
                              case EnemyType.¾ÅÎ²:
                                  PlayerPrefs.SetInt("FoxIsDead", 0);
                                  BossItems[4].GetChild(0).GetChild(1).gameObject.SetActive(false);
                                  FoxBtn.enabled = true;                                  
                                  break;
                          }
                          Timers[index].gameObject.SetActive(false);                          
                      }
                  })
                  .AddTo(this);
        
            Observable.Timer(TimeSpan.FromSeconds(totalTime + 1))
            .Subscribe(_ =>
            {
                intervalDisposable.Dispose();
            }).AddTo(this);
    }
}
