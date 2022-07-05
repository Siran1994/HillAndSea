using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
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
    public Text Desc;
    public GameObject RewardPanel;
    public Button AdGetBtn;

    public GameObject LosePanel;
    public Button ReStartBtn;
    public Button AdReceiveBtn;   

    public GameObject BossTipPanel;
    public GameObject TipBg;
    public Text tip;
    public Button ConfirmBtn;  

    private void Start()
    {
        Application.targetFrameRate = 30;

        progress.fillAmount = 0;
        ResumeBtn.onClick.AddListener(delegate { });
        AdGetBtn.onClick.AddListener(delegate { });
        ReStartBtn.onClick.AddListener(delegate
        {
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerCtrl.Instance.PlayerInitialInfo();
                LevelMgr.LoadNextLv(1);
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            LosePanel.SetActive(false);
            PlayerCtrl.Instance.currentPlayerData.hp = PlayerCtrl.Instance.currentPlayerData.maxHp;

            Observable.Timer(TimeSpan.FromSeconds(0.8f))
               .Subscribe(delegate
               {
                   PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                   {
                       Destroy(PlayerCtrl.Instance.PlayerModel);
                       GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp),
                       PlayerCtrl.Instance.ModelNode);
                       var MonsterID = PlayerPrefs.GetInt("MonsterID", 0);
                       PlayerCtrl.Instance.InitInfo((PlayerType)MonsterID, false);
                       PlayerCtrl.Instance.canMove = true;
                       Messenger.Broadcast("InitData");
                       Destroy(effct, 2f);
                       PlayerCtrl.Instance.isDie = false;
                   });
               });
        });      
    }
    public void ShowBossTipPanel(bool isShow,string Tips,Action callBack)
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
        tip.text = Tips;
        ConfirmBtn.onClick.AddListener(delegate { callBack(); });
    }


    public void ShowLoadingPanel()
    {
        LoadingPanel.SetActive(true);
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
        {
            LoadingPanel.SetActive(false);
        });
    }

    float interval = 20;

    private void LateUpdate()
    {
        if (Time.frameCount% interval==0)
        {
            GC.Collect();
        }
    }
}
