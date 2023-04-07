using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections;
using System;
using UniRx;
using Tangzx.ABSystem;
using Debug = UnityEngine.Debug;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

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
    public bool isBossRoom = false;//当前是否Boss房
    public bool isEnableAB = false;//当前是否启用AB系统
    public PlayerTable playerTable;

    public string ZipID = "AssetBundles.zip";
    public string path = "http://allgame.test.efunent.com/group2/test1/AssetBundles.zip";

    public LoadAndUnZip LoadAndUnZip;
    public float m_downCur, m_totalLen;

    new void Awake()
    {
        base.Awake();               
    }
    private void Start()
    {
       // LoadAndUnZip.StartCoroutine(LoadAndUnZip.DownLoadZip(ZipID, path));
        AssetBundleManager.Instance.LoadPrefab("DataManager", (go) =>
        {
            AssetBundleManager.Instance.LoadScriptableObject("PlayerTable", (table) =>
            {
                playerTable = table;
                LoadScene(SceneId.首页场景);
            });
        });
    }

    public void LoadScene(SceneId sceneId, Action action = null)
    {
        StartCoroutine(LoadSceneAsync(sceneId, action));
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
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }

    public SceneId EnterTargetScene()
    {
        SceneId SceneId = SceneId.始龙之地;
        if (LevelMgr.Instance.playerTable.lv >= 1 && LevelMgr.Instance.playerTable.lv <= 15)
            SceneId = SceneId.始龙之地;
        if (LevelMgr.Instance.playerTable.lv >= 16 && LevelMgr.Instance.playerTable.lv <= 30)
            SceneId = SceneId.九黎沼泽;
        if (LevelMgr.Instance.playerTable.lv >= 31 && LevelMgr.Instance.playerTable.lv <= 45)
            SceneId = SceneId.大荒之地;
        if (LevelMgr.Instance.playerTable.lv >= 46 && LevelMgr.Instance.playerTable.lv <= 60)
            SceneId = SceneId.劫烬火山;
        if (LevelMgr.Instance.playerTable.lv >= 60)
            SceneId = SceneId.失落天宫;
        return SceneId.始龙之地;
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
                CheckTransDoor(sceneId);//传送门检测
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
                        TaskSystem.Instance.CheckTask(1020, 20);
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
    public void CheckTransDoor(SceneId sceneId)//传送门检测
    {
        switch (sceneId)
        {
            case SceneId.始龙之地:
                if (LevelMgr.Instance.playerTable.lv >= 10)
                    Messenger.Broadcast("OpenDoor");
                break;           
            case SceneId.九黎沼泽:
                if (LevelMgr.Instance.playerTable.lv >= 20)
                    Messenger.Broadcast("OpenDoor");
                break;           
            case SceneId.大荒之地:
                if (LevelMgr.Instance.playerTable.lv >= 30)
                    Messenger.Broadcast("OpenDoor");
                break;
            case SceneId.劫烬火山:
                if (LevelMgr.Instance.playerTable.lv >= 40)
                    Messenger.Broadcast("OpenDoor");
                break;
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

public class LoadAndUnZip
{
    public IEnumerator DownLoadZip(string ZipID, string url)
    {
        WWW www = new WWW(url);
        long fileSize = www.bytes.Length;//文件总大小
        float downloadSpeed = 0f;
        while (!www.isDone)
        {
            float progress = www.progress;
            float speed = www.bytesDownloaded / www.progress;
            downloadSpeed = Mathf.Lerp(downloadSpeed, speed, Time.deltaTime * 10f);
            Debug.Log("Download speed: " + downloadSpeed + " bytes per second");
            yield return null;
        }
        yield return www;
        if (www.error == null)
        {
            Debug.Log("下载成功");
            string dir = Application.streamingAssetsPath;
            Debug.Log(dir);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            yield return new WaitForEndOfFrame();
            //直接使用 将byte转换为Stream，省去先保存到本地在解压的过程
            if (SaveZip(ZipID, url, www.bytes))
                Debug.Log("解压完成!");
            else
                Debug.Log("解压失败!");
        }
        else
            Debug.Log(www.error);
    }

    public bool SaveZip(string ZipID, string url, byte[] ZipByte, string password = null)
    {
        bool result = true;
        FileStream fs = null;
        ZipInputStream zipStream = null;
        ZipEntry ent = null;
        string fileName;
        ZipID = Application.streamingAssetsPath + "/";
        if (!Directory.Exists(ZipID))
            Directory.CreateDirectory(ZipID);
        try
        {
            //直接使用 将byte转换为Stream，省去先保存到本地在解压的过程
            Stream stream = new MemoryStream(ZipByte);
            zipStream = new ZipInputStream(stream);

            if (!string.IsNullOrEmpty(password))
            {
                zipStream.Password = password;
            }
            while ((ent = zipStream.GetNextEntry()) != null)
            {
                if (!string.IsNullOrEmpty(ent.Name))
                {
                    fileName = Path.Combine(ZipID, ent.Name);

                    #region      Android
                    fileName = fileName.Replace('\\', '/');

                    if (fileName.EndsWith("/"))
                    {
                        Directory.CreateDirectory(fileName);
                        continue;
                    }
                    #endregion
                    fs = File.Create(fileName);

                    int size = 2048;
                    byte[] data = new byte[size];
                    while (true)
                    {
                        size = zipStream.Read(data, 0, data.Length);
                        if (size > 0)
                            fs.Write(data, 0, size);//解决读取不完整情况 //fs.Write(data, 0, data.Length);
                        else
                            break;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.Log(e.ToString());
            result = false;
        }
        finally
        {
            if (fs != null)
            {
                fs.Close();
                fs.Dispose();
            }
            if (zipStream != null)
            {
                zipStream.Close();
                zipStream.Dispose();
            }
            if (ent != null)
            {
                ent = null;
            }
            GC.Collect();
            GC.Collect(1);
        }
        return result;
    }

    internal void StartCoroutine(IEnumerator enumerator)
    {
        throw new NotImplementedException();
    }
}