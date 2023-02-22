using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using Tangzx.ABSystem;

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

    new void Awake()
    {
        base.Awake();               
    }
    private void Start()
    {
        LoadScene(1);      
    }  
   
    private void LoadScene(int lv)
    {        
        int nextScene = lv % (SceneManager.sceneCountInBuildSettings - 1);
        if (nextScene == 0)
            nextScene = SceneManager.sceneCountInBuildSettings - 1;
        sw.Reset();
        sw.Start();       
        SceneManager.LoadSceneAsync(nextScene);
        SceneManager.sceneLoaded += CallBack;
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

    
    public  void LoadNextLv(int lv)
    {
        LoadScene(lv);
    }    
}


