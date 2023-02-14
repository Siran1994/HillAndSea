using DG.Tweening;
using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class ChallengePanel : MonoBehaviour
{
    public Transform[] BossItems;

    public Button ScoBtn;//巨蝎
    public Button ApeBtn;//猿猴  
    public Button DarBtn;//火龙  
    public Button KunBtn;//巨鲲
    public Button FoxBtn;//九尾

    public Text[] Timers;//计时器   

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
        if (PlayerTable.Instance.lv >= 10)
        {
            BossItems[0].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("ScoIsDead", 0) == 1)
            {
                BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(true);
                ScoBtn.enabled = false;
                Timers[0].gameObject.SetActive(true);
            }
            else
            {
                BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(false);
                ScoBtn.enabled = true;
                Timers[0].gameObject.SetActive(false);
            }                     
        }
        if (PlayerTable.Instance.lv >= 20)
        {
            BossItems[1].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("ApeIsDead", 0) == 1)
            {
                BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(true);
                ApeBtn.enabled = false;
                Timers[1].gameObject.SetActive(true);
            }
            else
            {
                BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(false);
                ApeBtn.enabled = true;
                Timers[1].gameObject.SetActive(false);
            }                 
        }
        if (PlayerTable.Instance.lv >= 30)
        {
            BossItems[2].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("DarIsDead", 0) == 1)
            {
                BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(true);
                DarBtn.enabled = false;
                Timers[2].gameObject.SetActive(true);
            }
            else
            {
                BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(false);
                DarBtn.enabled = true;
                Timers[2].gameObject.SetActive(false);
            }                
        }
        if (PlayerTable.Instance.lv >= 40)
        {
            BossItems[3].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("KunIsDead", 0) == 1)
            {
                BossItems[3].GetChild(0).GetChild(1).gameObject.SetActive(true);
                KunBtn.enabled = false;
                Timers[3].gameObject.SetActive(true);
            }
            else
            {
                BossItems[3].GetChild(0).GetChild(1).gameObject.SetActive(false);
                KunBtn.enabled = true;
                Timers[3].gameObject.SetActive(false);
            }                
        }
        if (PlayerTable.Instance.lv >= 50)
        {
            BossItems[4].GetChild(1).gameObject.SetActive(false);
            if (PlayerPrefs.GetInt("FoxIsDead", 0) == 1)
            {
                BossItems[4].GetChild(0).GetChild(1).gameObject.SetActive(true);
                FoxBtn.enabled = false;
                Timers[4].gameObject.SetActive(true);
            }
            else
            {
                BossItems[4].GetChild(0).GetChild(1).gameObject.SetActive(false);
                FoxBtn.enabled = true;
                Timers[4].gameObject.SetActive(false);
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
                tip1.text = "推荐等级: 15";
                tip2.text = "是否进入黄金沙漠,挑战魔鏖巨蝎?";
                BossImg.sprite = BossIcons[0];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 10);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("firstClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.巨蝎);
                    EnterBtn.onClick.RemoveAllListeners();                                      
                });
                break;
            case 1:
                tip1.text = "推荐等级: 25";
                tip2.text = "是否进入旷野森林,挑战齐天巨猿?";
                BossImg.sprite = BossIcons[1];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 11);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("secondClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.白猿);
                    EnterBtn.onClick.RemoveAllListeners();                                        
                });
                break;
            case 2:
                tip1.text = "推荐等级: 35";
                tip2.text = "是否进入炎热地狱,挑战炼狱魔龙?";
                BossImg.sprite = BossIcons[2];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 12);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("thirdClickBossChallenge");                  
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.火龙);
                    EnterBtn.onClick.RemoveAllListeners();                                 
                });
                break;
            case 3:
                tip1.text = "推荐等级: 45";
                tip2.text = "是否进入无尽大海,挑战噬月巨鲲?";
                BossImg.sprite = BossIcons[3];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 13);
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("fourthClickBossChallenge");
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.巨鲲);
                    EnterBtn.onClick.RemoveAllListeners();                                    
                });
                break;
            case 4:
                tip1.text = "推荐等级: 55";
                tip2.text = "是否进入青丘之山,挑战涂山九尾?";
                BossImg.sprite = BossIcons[4];
                BossPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 13);
                EnterBtn.onClick.AddListener(delegate
                {                    
                    MusicManager.Instance.PlaySound(16);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.九尾狐);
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
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;
    }
    public void StartTimer(EnemyType currentEnemyType)
    {        
      
        switch (currentEnemyType)
        {
            case EnemyType.巨蝎:
                Observable.Timer(TimeSpan.FromSeconds(180))
                .Subscribe(_ =>
                {                    
                    PlayerPrefs.SetInt("ScoIsDead", 0);
                })
                .AddTo(this);
               
                break;
            case EnemyType.血猿:
                Observable.Timer(TimeSpan.FromSeconds(240)) 
                    .TimeInterval()
                .Subscribe(_ =>
                {

                    Debug.Log("300秒到了");
                    PlayerPrefs.SetInt("ApeIsDead", 0);
                })
                .AddTo(this);
                break;
            case EnemyType.火龙:
                Observable.Timer(TimeSpan.FromSeconds(300))
                .Subscribe(_ =>
                {
                    Debug.Log("5秒到了");
                    PlayerPrefs.SetInt("DarIsDead", 0);
                })
                .AddTo(this);
                break;
            case EnemyType.巨鲲:
                Observable.Timer(TimeSpan.FromSeconds(360))
                .Subscribe(_ =>
                {
                    Debug.Log("5秒到了");
                    PlayerPrefs.SetInt("KunIsDead", 0);
                })
                .AddTo(this);
                break;
            case EnemyType.九尾:
                Observable.Timer(TimeSpan.FromSeconds(420))
                .Subscribe(_ =>
                {
                    Debug.Log("5秒到了");
                    PlayerPrefs.SetInt("FoxIsDead", 0);
                })
                .AddTo(this);
                break;
        }
    }
   
    void Timer(int scened)
    {
        int i = 0;
        Observable.Interval(TimeSpan.FromSeconds(1))
                  .Subscribe(_ =>
                  {
                      i += 1;
                      if (i >= scened)
                      {
                          i = scened;

                      }
                         
                      Timers[0].text = ToTimeFormat(180 - i);
                  })
                  .AddTo(this);
    }

    string ToTimeFormat(int time)
    {
        int seconds = time;

        int minute = seconds % 3600 / 60;

        seconds = seconds % 3600 % 60;

        return string.Format("{0:D2}:{1:D2}", minute, seconds);
    }
}
