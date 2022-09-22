using LitJson;
using System.IO;
using System.Text;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private string path
    {
        get
        {
#if UNITY_EDITOR
            return Application.streamingAssetsPath + "/Data.txt";
#elif UNITY_ANDROID
            return Application.persistentDataPath + "/Data.txt";
#endif
        }
    }

    public void DataInit()
    {
        Data data = new Data
        {
            skillName = ""
        };
        string js = JsonMapper.ToJson(data);       
        CreatTxt(js);
    }
    public void CreatTxt(string txt)
    {
        FileStream file = new FileStream(path, FileMode.Create);
        byte[] bts = Encoding.UTF8.GetBytes(txt);
        file.Write(bts, 0, bts.Length);
        if (file != null)
        {
            //清空缓存
            file.Flush();
            // 关闭流
            file.Close();
            //销毁资源
            file.Dispose();
        }
    }

    public void SaveData()
    {
        Data data = new Data
        {
           
        };
        string js = JsonMapper.ToJson(data);
        WriteTxt(js);
    }

    public void WriteTxt(string newTxt)
    {
        File.WriteAllText(path, newTxt);
    }
    public void GetData()
    {
        if (File.Exists(path))
        {
            string str = File.ReadAllText(path, Encoding.UTF8);
            Data data = JsonMapper.ToObject<Data>(str);
            GetNewDate(data);

        }
        else
        {
            DataInit();
            string str = File.ReadAllText(path, Encoding.UTF8);
            Data data = JsonMapper.ToObject<Data>(str);
            GetNewDate(data);
        }
    }

    private void GetNewDate(Data data)
    {
       
    }
}
public class Data
{
    public string skillName;   
}
