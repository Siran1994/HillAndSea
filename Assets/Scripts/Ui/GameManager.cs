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

    public GameObject BossChallengePanel;
    private void Init()
    {
        Application.targetFrameRate = 30;
        progress.fillAmount = 0;
        if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
            RewardPanel.SetActive(true);
        else
            RewardPanel.SetActive(false);
        LoadingPanel.SetActive(false);
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
        BossTipPanel.SetActive(false);
        BossChallengePanel.SetActive(false);
    }

    private void Start()
    {
        Init();        

        ResumeBtn.onClick.AddListener(delegate 
        {
            PlayerPrefs.SetInt("isFirstGame", 1);
            PlayerPrefs.SetInt("isHaveRole", 0);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerPrefs.SetInt("ScoIsDead", 0);
                PlayerPrefs.SetInt("ApeIsDead", 0);
                PlayerPrefs.SetInt("DarIsDead", 0);
                PlayerPrefs.SetInt("StageID", 0);
                LevelMgr.LoadNextLv(1);
            });
        });
        AdGetBtn.onClick.AddListener(delegate 
        {
            PlayerCtrl.Instance.ShowMissonTips("³É¹¦½âËøºìÁ«»ðÁúµ°!");
            RewardPanel.SetActive(false);
        });
        ReStartBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(1);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerPrefs.SetInt("ScoIsDead", 0);
                PlayerPrefs.SetInt("ApeIsDead", 0);
                PlayerPrefs.SetInt("DarIsDead", 0);
                PlayerPrefs.SetInt("StageID", 0);
                LevelMgr.LoadNextLv(1);
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            MusicManager.Instance.PlaySound(1);
            LosePanel.SetActive(false);
            PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;

            TimeManager.DelayCallBack(0.8f, delegate 
            {
                PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                {
                    Destroy(PlayerCtrl.Instance.PlayerModel);
                    GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp),
                    PlayerCtrl.Instance.ModelNode);                   
                    PlayerCtrl.Instance.InitInfo(false);
                    PlayerCtrl.Instance.canMove = true;
                    Messenger.Broadcast("InitData");
                    Destroy(effct, 2f);
                    PlayerCtrl.Instance.isDie = false;
                    PlayerCtrl.Instance.transform.position = new Vector3(PlayerCtrl.Instance.transform.position.x, 32f, PlayerCtrl.Instance.transform.position.z);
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
        progress.fillAmount = 0;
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
