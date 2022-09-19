using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using DG.Tweening;
using UnityEngine.UI;
using UnityEditor;

[HelpURL("https://github.com/Siran1994/MyTools")]
[DisallowMultipleComponent]
[DefaultExecutionOrder(-999)]
public class LevelMgr : MonoSigleton<LevelMgr>
{
    static Stopwatch sw = new Stopwatch();
    public static string LoadTime = string.Empty;

    static Image image;  
   
    new void Awake()
    {
        base.Awake();
        if (PlayerPrefs.GetInt("ClearData", 0) == 0)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.SetInt("ClearData", 1);
        }
        image = GameObject.Find("Init/Loading").GetComponent<Image>();       
    }
    private void Start()
    {
        LoadScene(1);
    }

    private void LoadNextSceneDelay()
    {
        
    }
    static void SetColorAlpha(float alpha)
    {
        alpha = Mathf.Clamp01(alpha);
        var c = image.color;
        c.a = alpha;
        image.color = c;
    }
    static int tmpLv;
    private static void LoadScene(int lv)
    {
        SetColorAlpha(0);
        tmpLv = lv;
        image.DOFade(1, 1).OnComplete(delegate
        {
            int nextScene = lv % (SceneManager.sceneCountInBuildSettings - 1);
            if (nextScene == 0)
                nextScene = SceneManager.sceneCountInBuildSettings - 1;

            sw.Reset();
            sw.Start();
            SceneManager.LoadSceneAsync(nextScene);
            SceneManager.sceneLoaded += CallBack;
        });        
    }
    public static void CallBack(Scene scene, LoadSceneMode sceneType)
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
        SetColorAlpha(1);
        image.DOFade(0, 1);       
        LoadTime = string.Format("加载: {0} ms", sw.ElapsedMilliseconds);
        sw.Stop();
    }

    
    public static void LoadNextLv(int lv)
    {
        LoadScene(lv);
    }    
}


