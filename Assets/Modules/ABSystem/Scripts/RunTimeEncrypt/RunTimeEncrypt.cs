using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public class RunTimeEncrypt
{
    public static string KEY = "_PandaGame_";//注意了，是8个字符，64位
    public static Encoding ENCODING = Encoding.UTF8;

    /// <summary>
    /// DES加密
    /// </summary>
    public static string DesEncrypt(string data, string key)
    {
        byte[] byKey = ENCODING.GetBytes(key);
        byte[] byIV = byKey;

        MemoryStream ms = new MemoryStream();
        DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
        CryptoStream cst = new CryptoStream(ms, cryptoProvider.CreateEncryptor(byKey, byIV), CryptoStreamMode.Write);
        StreamWriter sw = new StreamWriter(cst);
        sw.Write(data);
        sw.Flush();
        cst.FlushFinalBlock();
        sw.Flush();
        string ret = Convert.ToBase64String(ms.GetBuffer(), 0, (int)ms.Length);

        sw.Close();
        cst.Close();
        ms.Close();

        return ret;
    }

    /// <summary>
    /// DES解密
    /// </summary>
    public static string DesDecrypt(string data, string key)
    {
        byte[] byKey = ENCODING.GetBytes(key);
        byte[] byIV = byKey;
        byte[] byEnc = Convert.FromBase64String(data);

        DESCryptoServiceProvider cryptoProvider = new DESCryptoServiceProvider();
        MemoryStream ms = new MemoryStream(byEnc);
        CryptoStream cst = new CryptoStream(ms, cryptoProvider.CreateDecryptor(byKey, byIV), CryptoStreamMode.Read);
        StreamReader sr = new StreamReader(cst);
        string ret = sr.ReadToEnd();

        sr.Close();
        cst.Close();
        ms.Close();

        return ret;
    }

    public static byte[] DesDecrypt(byte[] data, string key)
    {
        string strData = ENCODING.GetString(data);
        strData = DesDecrypt(strData, key);
        byte[] ret = ENCODING.GetBytes(strData);
        return ret;
    }

    public static byte bunldekey = 150;
    public static byte[] EncyptOrDesAssetBunlde(byte[] fileBytes)
    {
        int length = fileBytes.Length;
        for (int j = 0; j < length; ++j)
        {
            //对fileBytes中的每一byte都和10011101做异或运算。  
            fileBytes[j] = (byte)(fileBytes[j] ^ bunldekey);
        }

        return fileBytes;
    }
}
