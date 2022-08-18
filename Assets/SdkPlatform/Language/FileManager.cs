using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class FileManager : MonoBehaviour
{


   
    public static Dictionary<string,string> addht= new Dictionary<string, string>();


    public static void addRootText(GameObject gopart)
    {
        string Path = "E:/languageconfig.txt";
        if (System.IO.File.Exists(Path))
        {
            System.IO.File.Delete(Path);
        }

        //Transform[] componentsInChildren = gopart.transform.GetComponentsInChildren<Transform>(true);


        //for (int i = 0; i < componentsInChildren.Length; i++)
        //{
        //    Text component = componentsInChildren[i].GetComponent<Text>();
        //    if (component)
        //    {

        //        MonoBehaviour.print("---Text name---" + component.text);

        //        string key = component.text;
        //        if (!addht.ContainsKey(key)&& !IsNumeric(key))
        //        {
        //            //  string key = spriteArr[i].name + "_" + spriteArr[i].textureRect.width + "_" + spriteArr[i].textureRect.height;
        //            addht.Add(key,"");

        //            // print(key);
        //        }
        //    }

        //}
      
        //foreach (KeyValuePair<string, string> item in addht)
        //{
          
        //    string key = "{\"1.0\"" + ",\""+ item.Key+"\",\"\"},";
        //    WriteFile("E:/languageconfig.txt", key);
        //}
       
    }
    public static void partText(GameObject gopart)
    {
        Transform[] componentsInChildren = gopart.transform.GetComponentsInChildren<Transform>(true);


        for (int i = 0; i < componentsInChildren.Length; i++)
        {
            Text component = componentsInChildren[i].GetComponent<Text>();
            if (component)
            {

                //MonoBehaviour.print("---Text name---" + component.text);

                string key = component.text;
                if (!addht.ContainsKey(key) && !IsNumeric(key))
                {
                    //  string key = spriteArr[i].name + "_" + spriteArr[i].textureRect.width + "_" + spriteArr[i].textureRect.height;
                    addht.Add(key, "");
                    string value = "{\"1.0\","+ "\"\",\"" + key + "\"},";
                    WriteFile("E:/languageconfig.txt", value);
                    // print(key);
                }
            }

        }
    }
    public static void WriteFile(string Path, string Strings)
    {
      
        if (LanguageManager._instance && LanguageManager._instance.printTextArrr)
        {

        }
        else
        {
            return;
        }
        if (!System.IO.File.Exists(Path))
        {
            //Directory.CreateDirectory(Path);

            System.IO.FileStream f = System.IO.File.Create(Path);
            f.Close();
            f.Dispose();
        }
        System.IO.StreamWriter f2 = new System.IO.StreamWriter(Path, true, System.Text.Encoding.UTF8);
        f2.WriteLine(Strings);
        f2.Close();
        f2.Dispose();


    }
    public static bool IsNumeric(string value)
    {
        return Regex.IsMatch(value, @"^[+-]?\d*[.]?\d*$");
    }
}
