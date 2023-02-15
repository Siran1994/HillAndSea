using System.Collections;
using UnityEngine;

namespace Game.ABSystem
{
    /// <summary>
    /// 在IOS下的加载
    /// 注意：
    /// IOS下加载可以进行优化：直接在raw目录里进行File读取
    /// </summary>
    public class IOSAssetBundleLoader : MobileAssetBundleLoader
    {
        private WWW _loadAssetBundleWww;
        protected override IEnumerator LoadFromPackage()
        {
            _assetBundleSourceFile = bundleManager.pathResolver.GetBundleSourceFile(bundleName, true);

            _loadAssetBundleWww = new WWW(_assetBundleSourceFile);
            yield return _loadAssetBundleWww;
            if (_loadAssetBundleWww == null) yield break;
            if (_loadAssetBundleWww.error != null)
            {
                Debug.LogError("_loadAssetBundleWww error:" + _assetBundleSourceFile);
                yield break;
            }

            if (_loadAssetBundleWww.isDone)
            {
                byte[] decodebundle = RunTimeEncrypt.EncyptOrDesAssetBunlde(_loadAssetBundleWww.bytes);
                _bundle = AssetBundle.LoadFromMemory(decodebundle);
                this.Complete();
            }
            _loadAssetBundleWww.Dispose();
            _loadAssetBundleWww = null;
        }
    }
}