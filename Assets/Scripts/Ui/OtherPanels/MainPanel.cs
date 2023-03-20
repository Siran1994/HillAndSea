using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
    public Button SettingBtn;//设置按钮

    public GameObject StartBg; //开始界面
    public Button StartBgBtn;//首页开始
    public Button StartGameBtn;//继续游戏
    public Image HatchProgress;//进度条
    public Text tips;//进度提示  
    private void Start()
    {
        ADManager._instance.onEvent("enterGame");
        //设置按钮
        SettingBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });
        //进入游戏
        StartGameBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("ClickStartGame");
            MusicManager.Instance.PlaySound(11);
            LevelMgr.Instance.LoadScene(2,delegate 
            {
                if (LevelMgr.Instance.GameManager == null)
                    LevelMgr.Instance.GameManager = Instantiate(LevelMgr.Instance.manager).gameObject;
                else
                    LevelMgr.Instance.GameManager.SetActive(true);
            });
        });
    }

    public void ShowHatchProgress(Action action)
    {
        HatchProgress.fillAmount = 0;
        tips.text = "当前孵化进度:0%";
        HatchProgress.transform.parent.gameObject.SetActive(true);       
        HatchProgress.DOFillAmount(1, OtherSetting.Instance.HatchTime)
            .OnUpdate(delegate
            {
                tips.text = "当前孵化进度:" + (int)(HatchProgress.fillAmount * 100) + " %";
            })
            .OnComplete(delegate
            {
                action();              
                MusicManager.Instance.PlaySound(9);
                HatchProgress.fillAmount = 1;
                HatchProgress.transform.parent.gameObject.SetActive(false);               
            });
    }

}
