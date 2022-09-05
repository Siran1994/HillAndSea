using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;

        LoadingPanel.SetActive(false);
        WinPanel.SetActive(false);
        RewardPanel.SetActive(false);
        LosePanel.SetActive(false);
    }

    public GameObject LoadingPanel;
    public Image progress;

    public GameObject WinPanel;
    public Button ResumeBtn;
    public Button TurnBtn;
    public Text Desc;
    public GameObject RewardPanel;
    public Button AdGetBtn;

    public GameObject LosePanel;
    public Button ReStartBtn;
    public Button AdReceiveBtn;   

    public GameObject BossTipPanel;
    public GameObject TipBg;
    public Text title;
    public Text tip;
    public Button ConfirmBtn;

    public BossFightPanel BossFightPanel;

    public GameObject UserGuidePanel;
    // �Զ������

    public GameObject EggPopPanel;
    public GameObject BackFromBossPop;
    public static bool BackFromBoss = false;
    public GameObject RevivePanel;
    public GameObject HaopingPanel;

    private void Init()
    {
        ADManager._instance.onEvent("enterGameInterface");       
        progress.fillAmount = 0;
        if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
            RewardPanel.SetActive(true);
        else
            RewardPanel.SetActive(false);
        LoadingPanel.SetActive(false);
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
        BossTipPanel.SetActive(false);
        BossFightPanel.gameObject.SetActive(false);        
    }

    public void Turn()
    {
        ADManager._instance.onEvent("clickReborn");
        PlayerPrefs.SetInt("isFirstGame", 1);
        PlayerPrefs.SetInt("isHaveRole", 0);
        LoadingPanel.SetActive(true);
        progress.fillAmount = 0;
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            LevelMgr.LoadNextLv(1);
            PlayerPrefs.SetInt("GameOver", 1);
        });
    }  

    private void Start()
    {
        Init();
        // ������Ϸ�󵹼�ʱ15���Ӻ󵯳���������
        if (PlayerPrefs.GetInt("Haoping") == 0)
        {
            Invoke("OpenHaoping", 900);
        }

        TimeManager.DelayCallBack(1.5f, delegate
         {
             if (PlayerPrefs.GetInt("ShowGuide", 0) == 0)
             {
                 PlayerCtrl.Instance.isGod = true;
                 UserGuidePanel.SetActive(true);
                 PlayerPrefs.SetInt("ShowGuide", 1);
             }
         });
        
        ResumeBtn.onClick.AddListener(delegate   //������Ϸ
        {
            PlayerPrefs.SetInt("GameOver", 2);
            WinPanel.SetActive(false);
             ADManager._instance.onEvent("clickContinue");
            Messenger.Broadcast("ShowTurn");
        });

        TurnBtn.onClick.AddListener(delegate     //�ֻ�ת��
        {
             ADManager._instance.onEvent("clickReborn");
            PlayerPrefs.SetInt("isFirstGame", 1);
            PlayerPrefs.SetInt("isHaveRole", 0);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerPrefs.SetInt("ScoIsDead", 0);
                PlayerPrefs.SetInt("ApeIsDead", 0);
                PlayerPrefs.SetInt("DarIsDead", 0);
                PlayerPrefs.SetInt("KunIsDead", 0);
                LevelMgr.LoadNextLv(1);
                PlayerPrefs.SetInt("GameOver", 1);
            });
        });

        AdGetBtn.onClick.AddListener(delegate 
        {
            ADManager._instance.showVideo(() =>
            {
                ShowMissonTips("�ɹ�����<color=#ffff00>����������</color>!");
                RewardPanel.SetActive(false);
            });
            
        });
        ReStartBtn.onClick.AddListener(delegate  //���㿪ʼ,�����ͷ�
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            Debug.Log("����ʱ�ȼ�: "+PlayerTable.Instance.lv);
            DeadPunishment(PlayerTable.Instance.lv);
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {               
                LevelMgr.LoadNextLv(1);
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            RevivePanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 12);
            ADManager._instance.onEvent("clickResurrection");
        });      
    }
    // �������
    public void Revive()
    {
        ADManager._instance.showVideo(() =>
        {
            MusicManager.Instance.PlaySound(1);
            LosePanel.SetActive(false);
            PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
            Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp), PlayerCtrl.Instance.ModelNode);

            TimeManager.DelayCallBack(0.3f, delegate
            {
                MusicManager.Instance.PlaySound(24);
                PlayerCtrl.Instance._animator.Play("Blend Tree");
                PlayerCtrl.Instance.canMove = true;
                Messenger.Broadcast("InitData");
                PlayerCtrl.Instance.isDie = false;
                ShowMissonTips("����3���ڴ����޵�״̬!");
            });
            TimeManager.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });

    }


    public void ShowBossTipPanel(bool isShow, string Tips, Action callBack, string Title = "Boss��ս")
    {       
        if (isShow)
        {
            BossTipPanel.SetActive(isShow);
            TipBg.transform.localScale = Vector3.zero;
            TipBg.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.Linear);
        }
        else
        {
            TipBg.transform.localScale = Vector3.one;
            TipBg.transform.DOScale(Vector3.zero, 0.5f).OnComplete(delegate 
            {
                BossTipPanel.SetActive(isShow);
            })
            .SetEase(Ease.Linear);
        }
        title.text = Title;
        tip.text = Tips;
        ConfirmBtn.onClick.AddListener(delegate { 
            callBack();
            if (BackFromBoss)
            {
                BackFromBoss = false;
                TimeManager.DelayCallBack(5f, delegate {
                    BackFromBossPop.SetActive(true);
                    ADManager._instance.showInsertDelay(0.5f, 6);
                });
            }
        });
    }
    public void ShowLoadingPanel()
    {
        progress.fillAmount = 0;
        LoadingPanel.SetActive(true);
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
        {
            LoadingPanel.SetActive(false);
        });
    }

    #region ��ʾģ��
    [Header("[��˾��ʾ]")]
    public Text tipsText;
    public void ShowMissonTips(string tipsMessage)
    {
        tipsText.transform.parent.gameObject.SetActive(true);
        tipsText.text = tipsMessage;
        tipsText.transform.parent.SetAsLastSibling();
        CancelInvoke("HideMissonTips");
        Invoke("HideMissonTips", 3);
    }

    private void HideMissonTips()
    {
        tipsText.transform.parent.gameObject.SetActive(false);
    }
    #endregion


    float interval = 50;

    private void LateUpdate()
    {
        if (Time.frameCount % interval == 0)
        {
            GC.Collect();
        }      
    }

    public void EggPopPanelAct()
    {
        TimeManager.DelayCallBack(5f, delegate
        {
            EggPopPanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 7);
        });
    }

    // �Զ������õĹ��ܺ���
    private void OpenHaoping()
    {
        HaopingPanel.SetActive(true);
        PlayerPrefs.SetInt("Haoping", 1);
    }

    public void ClickHaoping()
    {
        ADManager._instance.haoping();
        HaopingPanel.SetActive(false);
        Debug.Log("��������");
        PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
        TimeManager.DelayCallBack(1f, delegate
        {
            PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
            Messenger.Broadcast("UpdatePlayerExp", PlayerTable.Instance.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f));
        });
    }

    public void DeadPunishment(int lv)//�����ͷ�
    {
        PlayerTable.Instance.exp = 0;

        if (lv >= 1 && lv <= 10)
        {
            PlayerTable.Instance.lv = 1;
            PlayerTable.Instance.hpReceiveRate = 50;          
            PlayerTable.Instance.maxExp = 80;
            PlayerTable.Instance.maxHp = 400;
            PlayerTable.Instance.atkValue = 35;
            PlayerTable.Instance.def = 5;                    
        }
        else if (lv >= 11 && lv <= 20)
        {          
            PlayerTable.Instance.lv = 11;
            PlayerTable.Instance.hpReceiveRate = 240;          
            PlayerTable.Instance.maxExp = 640;
            PlayerTable.Instance.maxHp = 2400;
            PlayerTable.Instance.atkValue = 190;
            PlayerTable.Instance.def = 55;                       
        }
        else if (lv >= 21 && lv <= 30)
        {           
            PlayerTable.Instance.lv = 21;
            PlayerTable.Instance.hpReceiveRate = 590;           
            PlayerTable.Instance.maxExp = 1710;
            PlayerTable.Instance.maxHp = 5900;
            PlayerTable.Instance.atkValue = 619;
            PlayerTable.Instance.def = 164;                  
        }
        else if (lv >= 31 && lv <= 40)
        {            
            PlayerTable.Instance.lv = 31;
            PlayerTable.Instance.hpReceiveRate = 1500;           
            PlayerTable.Instance.maxExp = 3450;
            PlayerTable.Instance.maxHp = 15000;
            PlayerTable.Instance.atkValue = 1500;
            PlayerTable.Instance.def = 360;                   
        }
        else if (lv >= 41 && lv <= 50)
        {            
            PlayerTable.Instance.lv = 41;
            PlayerTable.Instance.hpReceiveRate = 3550;           
            PlayerTable.Instance.maxExp = 6200;
            PlayerTable.Instance.maxHp = 35500;
            PlayerTable.Instance.atkValue = 3700;
            PlayerTable.Instance.def = 900;                     
        }
        else
        {           
            PlayerTable.Instance.lv = 51;
            PlayerTable.Instance.hpReceiveRate = 5800;            
            PlayerTable.Instance.maxExp = 18100;
            PlayerTable.Instance.hp = 58000;
            PlayerTable.Instance.atkValue = 6100;
            PlayerTable.Instance.def = 2300;                   
        }
    }
}
