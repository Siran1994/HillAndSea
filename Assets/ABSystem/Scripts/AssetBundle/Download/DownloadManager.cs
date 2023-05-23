using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class DownloadManager : MonoBehaviour
{
    private UnityWebRequest request;   
    private float downloadSpeed = 0;
    private float progress = 0;
    private float lastUpdateTime;
    private float lastUpdateBytes;   
    public void StartDownload(string ZipID, string url, Action action)
    {
        StartCoroutine(DownloadFile(ZipID, url, action));
    }    
    IEnumerator DownloadFile(string ZipID, string url, Action action)
    {
        request = UnityWebRequest.Get(url);
        request.SendWebRequest();       
        while (!request.isDone)
        {
            float downloadProgress = request.downloadProgress;
            float contentLength = request.GetResponseHeader("Content-Length") != null ?
                float.Parse(request.GetResponseHeader("Content-Length")) : 0;
            progress = contentLength > 0 ? downloadProgress / contentLength : 0;

            float deltaTime = Time.realtimeSinceStartup - lastUpdateTime;
            float deltaBytes = request.downloadedBytes - lastUpdateBytes;
            downloadSpeed = deltaBytes / deltaTime;

            lastUpdateTime = Time.realtimeSinceStartup;
            lastUpdateBytes = request.downloadedBytes;

            LevelMgr.Instance.loadingPanel.UpdateDownloadInfo(downloadSpeed, request.downloadedBytes, contentLength);
            yield return null;
        }
        if (request.result == UnityWebRequest.Result.ConnectionError ||
            request.result == UnityWebRequest.Result.ProtocolError ||
            request.result == UnityWebRequest.Result.DataProcessingError)
        {
            Debug.LogError("下载出错: " + request.error);
        }
        else
        {
            Debug.Log("下载完成!");
            LevelMgr.Instance.loadingPanel.StartUnZip(false);//开始解压
            yield return new WaitForEndOfFrame();
            byte[] bytes = request.downloadHandler.data;          
            //直接使用 将byte转换为Stream，省去先保存到本地在解压的过程 
            if (SaveZip(bytes))
            {
                Debug.Log("解压完成!");
                LevelMgr.Instance.loadingPanel.StartUnZip(true);//开始解压
                action?.Invoke();
               // LevelMgr.Instance.loadingPanel.gameObject.SetActive(false);
            }
            else
                Debug.Log("解压失败!");
        }
    }
    public bool SaveZip(byte[] ZipByte, string password = null)
    {
        bool result = true;
        FileStream fs = null;
        ZipInputStream zipStream = null;
        ZipEntry ent = null;
        string fileName;
#if UNITY_EDITOR
        string unZipPath = Application.streamingAssetsPath + "/";
#elif UNITY_ANDROID
        string unZipPath = Application.persistentDataPath + "/";
#elif UNITY_IOS
       string unZipPath = Application.persistentDataPath + "/";
#endif                  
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
                    fileName = Path.Combine(unZipPath, ent.Name);                                  
                    fileName = fileName.Replace('\\', '/');
                    if (fileName.EndsWith("/"))
                    {                       
                        Directory.CreateDirectory(fileName);
                        continue;
                    }                   
                    fs = File.Create(fileName);
                    int size = 2048;
                    byte[] data = new byte[size];
                    while (true)
                    {
                        size = zipStream.Read(data, 0, data.Length);
                        if (size > 0)
                            fs.Write(data, 0, size);//解决读取不完整情况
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
                ent = null;
            GC.Collect();
            GC.Collect(1);
        }
        return result;
    }
}