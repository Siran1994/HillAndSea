using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections;
using System;
using UniRx;
using Tangzx.ABSystem;
using System.Text;

[HelpURL("https://github.com/Siran1994/MyTools")]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-999)]
public class LevelMgr : MonoSigleton<LevelMgr>
{
    static Stopwatch sw = new Stopwatch();
    public static string LoadTime = string.Empty;
    public bool isEnableABSystem = true;//当前是否启用AB包系统 
    //加载界面
    public LoadingPanel loadingPanel;
    //设置界面
    public SettingPanel settingPanel;
    public GameManager manager;
    [HideInInspector]
    public GameObject GameManagerGo;
    private AsyncOperation asyncOperation;
    [HideInInspector]
    public bool isBossRoom = false;//当前是否Boss房     
    public PlayerTable playerTable;

    public DownloadManager downloadManager;
    public string ServerPath = "http://allgame.test.efunent.com/group2/test1/";
    public string ProjectID = "HillAndSea/";
    public string ZipID = "AssetBundles.zip";
    new void Awake()
    {
        base.Awake();               
    }
    public string GetDownloadUrl(string Dic)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(ServerPath);
        sb.Append(ProjectID);
        sb.Append(Dic);
        sb.Append("/");
        sb.Append(ZipID);
        return sb.ToString();
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("IsDeleLocalData", 0) == 0)//是否删档
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("IsDeleLocalData", 1);
        }
        if (isEnableABSystem)
        {
            if (PlayerPrefs.GetInt("MainDownLoad", 0) == 1)
            {
                AssetBundleManager.Instance.LoadScriptableObject("PlayerTable", (table) =>
                {
                    playerTable = table;
                    LoadScene(SceneId.首页场景);
                });
            }
            else
            {
                downloadManager.StartDownload(ZipID, GetDownloadUrl("Main"), delegate
                {
                    PlayerPrefs.SetInt("MainDownLoad", 1);
                    AssetBundleManager.Instance.LoadScriptableObject("PlayerTable", (table) =>
                    {
                        playerTable = table;
                        LoadScene(SceneId.首页场景);
                    });
                });
            }
        }
        else
        {
            LoadScene(SceneId.首页场景);
        }       
    }
    public void LoadScene(SceneId sceneId, Action action = null)
    {
        if (isEnableABSystem)//AB包模式
        {
            if (sceneId == SceneId.首页场景)
            {
                StartCoroutine(LoadSceneAsync(sceneId, action));
            }
            else
            {
                if (PlayerPrefs.GetInt(sceneId.ToString(), 0) == 1)//已下载
                {
                    AssetBundleManager.Instance.LoadScene(sceneId.ToString(), (sceneName) =>
                    {
                        StartCoroutine(LoadSceneAsync(sceneId, action));
                    });
                }
                else
                {                    
                    downloadManager.StartDownload(ZipID, GetDownloadUrl("Scene" + ((int)sceneId - 1)), delegate
                    {
                        PlayerPrefs.SetInt(sceneId.ToString(), 1);
                        AssetBundleManager.Instance.LoadScene(sceneId.ToString(), (sceneName) =>
                        {
                            StartCoroutine(LoadSceneAsync(sceneId, action));
                        });
                    });
                }
            }          
        }
        else//单机包模式
        {
            StartCoroutine(LoadSceneAsync(sceneId, action));
        }
    }
    public IEnumerator LoadSceneAsync(SceneId sceneId, Action action)
    {
        sw.Reset();
        sw.Start();
        asyncOperation = SceneManager.LoadSceneAsync(sceneId.ToString());
        SceneManager.sceneLoaded += CallBack;
        if (sceneId != SceneId.首页场景)
        {
            if (sceneId != SceneId.神魔战场)
            {
                loadingPanel.gameObject.SetActive(true);
                loadingPanel.NorLoad.SetActive(true);
                loadingPanel.GdLoad.SetActive(false);
                loadingPanel.progress.fillAmount = 0;
                //loadingPanel.BgImg.sprite = loadingPanel.Bgs[0];
                loadingPanel.SetCurrentBg(sceneId);//设置当前场景背景图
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
                        SceneSetting(sceneId);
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
                            SceneSetting(sceneId);
                            TimeManager.Instance.DelayCallBack(0.5f, delegate { loadingPanel.gameObject.SetActive(false); });
                        })
                        .AddTo(this);
                });
            }
        }
        else
        {
            MusicManager.Instance.PlayMusic(0);
            if (GameManagerGo)
                GameManagerGo.SetActive(false);
        }        
    }
    public void CallBack(Scene scene, LoadSceneMode sceneType)
    {
        settingPanel.InitData();//默认低画质
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }

    public SceneId EnterTargetScene()
    {
        SceneId SceneId = SceneId.始龙之地;
#if UNITY_EDITOR
        if (playerTable.lv >= 1 && playerTable.lv <= 11)
            SceneId = SceneId.始龙之地;
        if (playerTable.lv > 11 && playerTable.lv <= 21)
            SceneId = SceneId.九黎沼泽;
        if (playerTable.lv > 21 && playerTable.lv <= 31)
            SceneId = SceneId.大荒之地;
        if (playerTable.lv > 31 && playerTable.lv <= 41)
            SceneId = SceneId.劫烬火山;
        if (playerTable.lv > 41 && playerTable.lv <= 60)
            SceneId = SceneId.蓬莱仙岛;
        if (playerTable.lv > 60)
            SceneId = SceneId.失落天宫;
        return SceneId.失落天宫;
#else
        switch ((SceneId)PlayerPrefs.GetInt("TargetScene"))
        {          
          
            case SceneId.黄金沙漠:              
            case SceneId.旷野森林:
            case SceneId.炎热地狱:
            case SceneId.无尽大海:
            case SceneId.青丘之山:
            case SceneId.神魔战场:        
            case SceneId.云顶天宫:
                if ((SceneId)PlayerPrefs.GetInt("TargetScene") == SceneId.神魔战场)
                    SceneId = SceneId.蓬莱仙岛;
                else
                    SceneId = (SceneId)(PlayerPrefs.GetInt("TargetScene", 2) - 1);
                break;
            case SceneId.始龙之地:              
            case SceneId.九黎沼泽:              
            case SceneId.大荒之地:               
            case SceneId.劫烬火山:              
            case SceneId.蓬莱仙岛:              
            case SceneId.失落天宫:
                SceneId = (SceneId)PlayerPrefs.GetInt("TargetScene", 2);
                break;
        }
        return SceneId;
#endif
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
                if (sceneId != SceneId.首页场景)
                    PlayerPrefs.SetInt("TargetScene", (int)sceneId);
                switch (sceneId)
                {
                    case SceneId.始龙之地:
                        MusicManager.Instance.PlayMusic(1);
                        isBossRoom = false;                       
                        break;
                    case SceneId.黄金沙漠:
                        MusicManager.Instance.PlayMusic(3);
                        isBossRoom = true;
                        ADManager._instance.onEvent("enterFirstBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;                       
                        break;
                    case SceneId.九黎沼泽:
                        MusicManager.Instance.PlayMusic(1);
                        isBossRoom = false;
                        break;
                    case SceneId.旷野森林:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterSecondBossRoom");
                        isBossRoom = true;
                        break;
                    case SceneId.大荒之地:
                        MusicManager.Instance.PlayMusic(1);
                        isBossRoom = false;
                        break;                  
                    case SceneId.炎热地狱:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterThirdBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        isBossRoom = true;
                        break;
                    case SceneId.劫烬火山:
                        MusicManager.Instance.PlayMusic(3);                       
                        CameraCtrl.Instance._cinemachineTargetYaw = 115;
                        isBossRoom = false;
                        break;
                    case SceneId.无尽大海:
                        MusicManager.Instance.PlayMusic(3);
                        ADManager._instance.onEvent("enterFourthBossRoom");
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        isBossRoom = true;
                        break;
                    case SceneId.蓬莱仙岛:
                        MusicManager.Instance.PlayMusic(3);                       
                        CameraCtrl.Instance._cinemachineTargetYaw = -90;
                        isBossRoom = false;
                        break;
                    case SceneId.青丘之山:
                        MusicManager.Instance.PlayMusic(3);
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        ADManager._instance.onEvent("EnterFoxScene");
                        isBossRoom = true;
                        break;
                    case SceneId.神魔战场:
                        MusicManager.Instance.PlayMusic(6);
                        GameManager.Instance.isGodWarMode = true;
                        Messenger.Broadcast("EnterGDMode", true);
                        ADManager._instance.onEvent("EnterGDScene");
                        isBossRoom = true;
                        break;
                    case SceneId.失落天宫:
                        MusicManager.Instance.PlayMusic(7);
                        ADManager._instance.onEvent("EnterSkyScene");
                        //传送到天宫任务
                        TaskSystem.Instance.CheckTask(1019, 19);
                        isBossRoom = true;
                        break;
                    case SceneId.云顶天宫:
                        MusicManager.Instance.PlayMusic(8);
                        CameraCtrl.Instance._cinemachineTargetYaw = 180;
                        ADManager._instance.onEvent("EnterTreeBossScene");
                        isBossRoom = true;
                        break;
                }
            }
        }        
    }    
    public SceneInfo GetSceneInfo()//获取当前场景信息
    {
        return GameObject.FindGameObjectWithTag("Scene").GetComponent<SceneInfo>();
    }
    //临时需求
    public void EnterBossScene(SceneId bossSceneId)//快捷进入目标场景
    {
        PlayerCtrl.Instance.canMove = false;
        var go = Instantiate(DataManager.Instance.effectTable.GetEffect(18));
        go.transform.position = PlayerCtrl.Instance.PlayerModel.transform.position;
        Destroy(go, 3f);
        TimeManager.Instance.DelayCallBack(2f, delegate
        {
            MusicManager.Instance.PlaySound(16);
            LoadScene(bossSceneId);
        });
    }   
}