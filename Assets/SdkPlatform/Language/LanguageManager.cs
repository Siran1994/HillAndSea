using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

using UnityEngine;
using UnityEngine.UI;

public class LanguageManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static LanguageManager _instance;

    public int languagType = 1;

    //是否汉译英
    public bool isChinese;
    //设置中文字体
    public Font font;
    //是否开启打印文字输出的文字在E:/languageconfig.txt下
    public bool printTextArrr;
    [HideInInspector]
    public Sprite[] spriteArr;
    static int changeType = 2;//1是，汉译英，2是英译汉
    public Hashtable ht;

    private void Awake()
    {
        // PlayerPrefs.DeleteAll();

        if (_instance == null)
            _instance = this;
        else
        {

            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);

        print("====Awake===000=");
        if (isChinese)
        {
            changeType = 1;
        }
        ht = new Hashtable();
#if UNITY_ANDROID && !UNITY_EDITOR
         using (AndroidJavaClass unityClass = new AndroidJavaClass ("com.unity3d.player.UnityPlayer")){
             using (AndroidJavaObject jo = unityClass.GetStatic<AndroidJavaObject> ("currentActivity")){
                languagType = jo.Call<int>("getLanguageType");
          }
        } 
#endif

        string[] imagefilepath = {
            "chinese/Textures",
            "chinese/Textures/LevelIcon",
            "chinese/UI 2.0",
            "chinese/UI 2.0/2.0",


        };
        int a = 0;
        for (int j = 0; j < imagefilepath.Length; j++)
        {
            Object[] texs = Resources.LoadAll(imagefilepath[j], typeof(Sprite));
            spriteArr = new Sprite[texs.Length];
            for (int i = 0; i < texs.Length; i++)
            {
                a++;

                spriteArr[i] = (Sprite)texs[i];

                string key = spriteArr[i].name;
                if (!ht.ContainsKey(key))
                {
                    //  string key = spriteArr[i].name + "_" + spriteArr[i].textureRect.width + "_" + spriteArr[i].textureRect.height;
                    ht.Add(key, spriteArr[i]);

                    // print(key);
                }

            }
#if UNITY_EDITOR
            FileManager.addRootText(this.gameObject);

#endif
        }

    }


    // Update is called once per frame
    void Update()
    {

    }

    public static int getLanguageType()
    {
        //   print("getLanguageType" + languagType);
        if (ADManager._instance.isGuoNei) {
            _instance.languagType = 1;
        }
        else
        {
            _instance.languagType = 0;
        }

        if (_instance.languagType == 1)
        {
            return 1;
        }
        if (_instance.languagType == 0)
        {
            return 2;
        }
        if (_instance.languagType == 2)
        {
            return 3;
        }
        if (_instance.languagType == 10)
        {
            return 4;
        }
        if (_instance.languagType == 9)
        {
            return 5;
        }
        if (_instance.languagType == 3)
        {
            return 6;
        }
        if (_instance.languagType == 13)
        {
            return 7;
        }
        if (_instance.languagType == 8)
        {
            return 8;
        }
        return 2;
    }
    public static string getLanguageText(string str)
    {
        string stt = str;
        int glt = getLanguageType();


        //str = str.Replace(" ", "");//去除空格


        for (int i = 0; i < LanguageConfig.languageArray.GetLength(0); i++)
        {

            if (str.Equals(LanguageConfig.languageArray[i, changeType]))
            {
                if (changeType == 2)
                {
                    /*如果多语言是1则用中文，是其他的则用英文
                     */
                    if (glt == 1)
                    {
                        stt = LanguageConfig.languageArray[i, glt];
                    }
                    else
                    {
                        stt = LanguageConfig.languageArray[i, 2];


                    }
                }
                else
                {
                    if (glt == 3)
                    {
                        stt = LanguageConfig.arlarr[i];
                    }
                    else
                    {
                        stt = LanguageConfig.languageArray[i, glt];


                    }
                }


                break;
            }


        }
        return stt;
    }

    public void changeText()
    {

        changeTextPart(GameObject.Find("Canvas"));
    }
    public void changeTextPart(GameObject gopart)
    {
        //中文不需要切换
        int lang = 1;
        if (changeType == 2)
        {

            lang = 2;
        }
        print(getLanguageType() + "+" + lang);
        if (getLanguageType() == lang)
        {
            return;
        }

        Transform[] componentsInChildren = gopart.transform.GetComponentsInChildren<Transform>(true);


        for (int i = 0; i < componentsInChildren.Length; i++)
        {

            if (componentsInChildren[i].GetComponent<Text>())
            {
                Text component = componentsInChildren[i].GetComponent<Text>();
                component.font = font;
                //MonoBehaviour.print("---Text name---" + component.name);
                //MonoBehaviour.print("---Text name---" + component.text);
                //MonoBehaviour.print(getLanguageText(component.text));
                component.text = getLanguageText(component.text);


            }
            else if (componentsInChildren[i].GetComponent<Image>())
            {
                Image component = componentsInChildren[i].GetComponent<Image>();
                //  MonoBehaviour.print("---Text name---" + component.name);


                changeEnglishImage(component);
            }

            else if (componentsInChildren[i].GetComponent<Button>())
            {
                if (componentsInChildren[i].GetComponent<Button>().transition == Selectable.Transition.SpriteSwap)
                {


                    SpriteState state = componentsInChildren[i].GetComponent<Button>().spriteState;
                    if (state.highlightedSprite != null)
                    {
                        string key = state.highlightedSprite.name + "_" + state.highlightedSprite.textureRect.width + "_" + state.highlightedSprite.textureRect.height;
                        if (ht.Contains(key))
                        {
                            state.highlightedSprite = (Sprite)ht[key];

                        }

                    }
                    if (state.pressedSprite != null)
                    {

                        string key = state.pressedSprite.name + "_" + state.pressedSprite.textureRect.width + "_" + state.pressedSprite.textureRect.height;
                        if (ht.Contains(key))
                        {
                            state.pressedSprite = (Sprite)ht[key];

                        }
                    }

                    if (state.disabledSprite != null)
                    {

                        string key = state.disabledSprite.name + "_" + state.disabledSprite.textureRect.width + "_" + state.disabledSprite.textureRect.height;
                        if (ht.Contains(key))
                        {
                            state.disabledSprite = (Sprite)ht[key];

                        }
                    }
                }

            }
        }
    }
    public void changeEnglishImage(Image img)
    {
        if (img.sprite == null && img != null)
        {
            return;
        }
        for (int i = 0; i < spriteArr.Length; i++)
        {

            //print(spriteArr[i] );
            //print(spriteArr[i].name+"===" + img.sprite.name);
            if (spriteArr[i] != null && spriteArr[i].name.Equals(img.sprite.name))
            {
                //  print("==="+ img.sprite.name);

                // print("==="+img.sprite.name);

                img.sprite = spriteArr[i];

                break;
            }

        }

    }


}
