using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections;
using System;
using UniRx;
using Debug = UnityEngine.Debug;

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
    public GameObject GameManagerGo;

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
                        action?.Invoke();
                        SceneSetting((SceneId)lv);
                        TimeManager.Instance.DelayCallBack(0.5f, delegate { loadingPanel.gameObject.SetActive(false); });
                    })
                    .AddTo(this);
            }
            else
            {             //神魔战场加载动画
                loadingPanel.ShowLoadingPanel(delegate
                {
                    Observable.EveryUpdate()
                        .Where(_ => asyncOperation.isDone)
                        .Take(1)
                        .Subscribe(delegate
                        {
                            action?.Invoke();
                            SceneSetting((SceneId)lv);
                            TimeManager.Instance.DelayCallBack(0.5f, delegate { loadingPanel.gameObject.SetActive(false); });
                        })
                        .AddTo(this);
                });
            }
        }
        else
        {
            MusicManager.Instance.PlayMusic(0, 0);
            if (GameManagerGo)
                GameManagerGo.SetActive(false);
        }        
    }
    public void CallBack(Scene scene, LoadSceneMode sceneType)
    {       
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }

    public int EnterTargetScene()
    {
        int SceneId = 2;
        if (PlayerTable.Instance.lv >= 1 && PlayerTable.Instance.lv <= 10)
            SceneId = 2;
        if (PlayerTable.Instance.lv >= 11 && PlayerTable.Instance.lv <= 20)
            SceneId = 4;
        if (PlayerTable.Instance.lv >= 21 && PlayerTable.Instance.lv <= 30)
            SceneId = 6;
        if (PlayerTable.Instance.lv >= 31 && PlayerTable.Instance.lv <= 40)
            SceneId = 10;
        if (PlayerTable.Instance.lv >= 41 && PlayerTable.Instance.lv <= 50)
            SceneId = 11;

        return SceneId;
    }  
    void SceneSetting(SceneId sceneId)
    {
        if (GameManagerGo.activeInHierarchy)
        {
            PlayerCtrl.Instance._controller.enabled = false;
            SceneInfo SceneInfo = GetSceneInfo();
            if (SceneInfo != null)
            {
                PlayerCtrl.Instance.transform.parent.position = SceneInfo.SceneStartPos.position;
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                PlayerCtrl.Instance.transform.localRotation = SceneInfo.SceneStartPos.localRotation;
                CameraCtrl.Instance._cinemachineTargetYaw = PlayerCtrl.Instance.transform.parent.eulerAngles.y - 360;
                PlayerCtrl.Instance._controller.enabled = true;
                PlayerCtrl.Instance.isGod = false;
                PlayerCtrl.Instance.canMove = true;
                switch (sceneId)
                {
                    case SceneId.始龙之地:
                    case SceneId.九黎沼泽:
                    case SceneId.大荒之地:
                        MusicManager.Instance.PlayMusic(1);
                        break;
                    case SceneId.黄金沙漠:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterFirstBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        break;
                    case SceneId.狂野森林:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterSecondBossRoom");
                        break;
                    case SceneId.炎热地狱:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterThirdBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        break;
                    case SceneId.无尽大海:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterFourthBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        break;
                    case SceneId.青丘之山:
                        MusicManager.Instance.PlayMusic(3);
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        ADManager._instance.onEvent("EnterFoxScene");
                        break;
                    case SceneId.神魔战场:
                        MusicManager.Instance.PlayMusic(6);
                        GameManager.Instance.isGodWarMode = true;
                        Messenger.Broadcast("EnterGDMode", true);
                        ADManager._instance.onEvent("EnterGDScene");
                        break;
                    case SceneId.失落天宫:
                        MusicManager.Instance.PlayMusic(7);
                        ADManager._instance.onEvent("EnterSkyScene");
                        //传送到天宫任务
                        TaskSystem.Instance.CheckTask(1020, 20);
                        break;
                    case SceneId.云顶天宫:
                        MusicManager.Instance.PlayMusic(8);
                        CameraCtrl.Instance._cinemachineTargetYaw = 180;
                        ADManager._instance.onEvent("EnterTreeBossScene");
                        break;
                }
            }
        }        
    }
    public SceneInfo GetSceneInfo()
    {
        return GameObject.FindGameObjectWithTag("Scene").GetComponent<SceneInfo>();
    }
}