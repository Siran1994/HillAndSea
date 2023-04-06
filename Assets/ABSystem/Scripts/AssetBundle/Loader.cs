using System;
using Tangzx.ABSystem;
using UnityEngine;

public class Loader : MonoBehaviour
{
    //加载游戏对象
    public  void LoadPrefab(string prefabName, Action<GameObject> action)
    {
        AssetBundleManager.Instance.Init(() =>
        {
            AssetBundleManager.Instance.Load("Assets.Prefabs." + prefabName + ".prefab", (abInfo) =>
            {
                Debug.Log("加载对象: " + prefabName);
                if (prefabName != string.Empty)
                {
                    //自动管理：当go被Destroy时，AB会被释放回收
                    var go = Instantiate(abInfo.mainObject) as GameObject;
                    go.name = prefabName;
                    action(go);
                }
            });
        });
    }
    //加载场景资源文件
    public void LoadScene(string sceneName, Action<string> action)
    {
        AssetBundleManager.Instance.Init(() =>
        {
            AssetBundleManager.Instance.Load("Assets.Scenes." + sceneName + ".unity", (abInfo) =>
            {
                Debug.Log("加载对象: " + sceneName);
                if (sceneName != string.Empty)
                {
                    Debug.Log("加载对象: " + abInfo.bundleName);
                    action(sceneName);
                }
            });
        });
    }
    //加载图片资源文件
    public void LoadTexture(string TexName, Action<Texture> action)
    {
        AssetBundleManager.Instance.Init(() =>
        {
            AssetBundleManager.Instance.Load("Assets.Textures." + TexName + ".png", (abInfo) =>
            {
                Debug.Log("加载对象: " + TexName);
                if (TexName != string.Empty)
                {
                    Debug.Log("加载对象: " + abInfo.bundleName);
                    // a.Retain();	//强制引用计数加一
                    // a.Release();	//引用计数减一
                    Texture tex = abInfo.mainObject as Texture;
                    abInfo.Require(this); //自动管理：当this被Destroy时，AB会被释放回收
                    action(tex);
                }
            });
        });
    }
}
