using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections;
using System;
using UniRx;

[HelpURL("https://github.com/Siran1994/MyTools")]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-999)]
public class LevelMgr : MonoSigleton<LevelMgr>
{
    static Stopwatch sw = new Stopwatch();
    public static string LoadTime = string.Empty;
    //加载界面
    public LoadingPanel loadingPanel;
    //设置界面
    public SettingPanel settingPanel;

    public GameManager manager;

    [HideInInspector]
    public GameObject GameManager;

    private AsyncOperation asyncOperation;
    new void Awake()
    {
        base.Awake();               
    }
    private void Start()
    {
        LoadScene(1);
    }

    public void LoadScene(int lv, Action action = null)
    {
        StartCoroutine(LoadSceneAsync(lv, action));
    }

    public IEnumerator LoadSceneAsync(int lv, Action action)
    {
        sw.Reset();
        sw.Start();
        asyncOperation = SceneManager.LoadSceneAsync(lv);
        SceneManager.sceneLoaded += CallBack;
        if (lv != 1)
        {
            if (lv != (int)SceneId.神魔战场)
            {
                loadingPanel.gameObject.SetActive(true);
                loadingPanel.NorLoad.SetActive(true);
                loadingPanel.GdLoad.SetActive(false);
                loadingPanel.progress.fillAmount = 0;
                loadingPanel.BgImg.sprite = loadingPanel.Bgs[0];
                while (!asyncOperation.isDone)
                {
                    loadingPanel.progress.fillAmount = asyncOperation.progress;
                    yield return null;
                }
                Observable.EveryUpdate()
                    .Where(_ => asyncOperation.isDone)
                    .Take(1)
                    .Subscribe(delegate
                    {
                        action();
                        TimeManager.Instance.DelayCallBack(0.5f, delegate { loadingPanel.gameObject.SetActive(false); });
                    })
                    .AddTo(this);
            }
            else
            {
                loadingPanel.ShowLoadingPanel(delegate
                {
                    Observable.EveryUpdate()
                        .Where(_ => asyncOperation.isDone)
                        .Take(1)
                        .Subscribe(delegate
                        {
                            action();
                            TimeManager.Instance.DelayCallBack(0.5f, delegate { loadingPanel.gameObject.SetActive(false); });
                        })
                        .AddTo(this);
                });//神魔战场加载动画
            }
        }
        else
        {
            if (GameManager)
            {
                GameManager.SetActive(false);
            }
        }
    }
    public void CallBack(Scene scene, LoadSceneMode sceneType)
    {
        switch (scene.buildIndex)
        {
            case 1:
                MusicManager.Instance.PlayMusic(0, 0);
                break;
            case 2:
                MusicManager.Instance.PlayMusic(1, 0);
                break;
        }        
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }       
}


