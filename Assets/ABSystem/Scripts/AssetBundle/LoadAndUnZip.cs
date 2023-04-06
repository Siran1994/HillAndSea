using ICSharpCode.SharpZipLib.Zip;
using System;
using System.Collections;
using System.IO;
using UnityEngine;

public class LoadAndUnZip : MonoBehaviour
{
    public string ZipID = "AssetBundles.zip";
    public string path = "http://allgame.test.efunent.com/group2/test1/AssetBundles.zip";   
    private void Start()
    {
        StartCoroutine(DownLoadZip(ZipID, path));
    }
    /// <summary>
    /// 下载
    /// </summary>
    /// <param name="ZipID" ZipID的名字，用于存储解压出的每一个Zip文件></param>
    /// <param name="url" Zip下载地址></param>
    /// <returns></returns>
    IEnumerator DownLoadZip(string ZipID, string url)
    {
        WWW www = new WWW(url);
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
    /// <summary> 
    /// 解压功能(下载后直接解压压缩文件到指定目录) 
    /// </summary> 
    /// <param name="wwwStream">www下载转换而来的Stream</param> 
    /// <param name="zipedFolder">指定解压目标目录(每一个Obj对应一个Folder)</param> 
    /// <param name="password">密码</param> 
    /// <returns>解压结果</returns> 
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
}
