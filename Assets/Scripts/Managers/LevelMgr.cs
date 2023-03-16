using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.Collections;
using UnityEngine.Events;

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
    private AsyncOperation asyncOperation;
    new void Awake()
    {
        base.Awake();               
    }
    private void Start()
    {
        LoadScene(1);
    }

    public void LoadScene(int lv, UnityAction<Scene, LoadSceneMode> action = null)
    {
        StartCoroutine(LoadSceneAsync(lv, action));
    }

    public IEnumerator LoadSceneAsync(int lv, UnityAction<Scene, LoadSceneMode> action)
    {
        sw.Reset();
        sw.Start();
        asyncOperation = SceneManager.LoadSceneAsync(lv);
        SceneManager.sceneLoaded += CallBack;
        SceneManager.sceneLoaded += action;
        if (lv != 1)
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

        loadingPanel.gameObject.SetActive(false);
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }       
}


