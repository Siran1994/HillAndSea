using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CreateAssetMenu(menuName = "Create PlayerTable", fileName = "PlayerTable")]
[Serializable]
public class PlayerTable : ScriptableObject
{
    private static PlayerTable instance;
    public static PlayerTable Instance
    {
        get
        {
            if (instance == null)
            {
                PlayerTable PlayerTable = (PlayerTable)Resources.Load("PlayerTable");
                instance = PlayerTable;                
            }
            return instance;
        }
    }

    public StateType stateType
    {
        get { return (StateType)PlayerPrefs.GetInt("stateType", 0); }
        set { PlayerPrefs.SetInt("stateType", (int)value); PlayerPrefs.Save(); }
    }
    public MonsterId monsterId
    {
        get { return (MonsterId)PlayerPrefs.GetInt("monsterId", 0); }
        set { PlayerPrefs.SetInt("monsterId", (int)value); PlayerPrefs.Save(); }
    }   
    public int lv
    {
        get { return PlayerPrefs.GetInt("lv", 1); }
        set { PlayerPrefs.SetInt("lv", value); PlayerPrefs.Save(); }
    }
    public float hpReceiveRate
    {
        get { return PlayerPrefs.GetFloat("hpReceiveRate", 0); }
        set { PlayerPrefs.SetFloat("hpReceiveRate", value); PlayerPrefs.Save(); }
    }
    public float exp
    {
        get { return PlayerPrefs.GetFloat("exp", 0); }
        set { PlayerPrefs.SetFloat("exp", value); PlayerPrefs.Save(); }
    }
    public float maxExp
    {
        get { return PlayerPrefs.GetFloat("maxExp", 60); }
        set { PlayerPrefs.SetFloat("maxExp", value); PlayerPrefs.Save(); }
    }
    public float hp
    {
        get { return PlayerPrefs.GetFloat("hp", 0); }
        set { PlayerPrefs.SetFloat("hp", value); PlayerPrefs.Save(); }
    }
    public float maxHp
    {
        get { return PlayerPrefs.GetFloat("maxHp", 0); }
        set { PlayerPrefs.SetFloat("maxHp", value); PlayerPrefs.Save(); }
    }
    public float atkValue
    {
        get { return PlayerPrefs.GetFloat("atkValue", 0); }
        set { PlayerPrefs.SetFloat("atkValue", value); PlayerPrefs.Save(); }
    }
    public float def
    {
        get { return PlayerPrefs.GetFloat("def", 0); }
        set { PlayerPrefs.SetFloat("def", value); PlayerPrefs.Save(); }
    }
    public float walkSpeed
    {
        get { return PlayerPrefs.GetFloat("walkSpeed", 4); }
        set { PlayerPrefs.SetFloat("walkSpeed", value); PlayerPrefs.Save(); }
    }
    public float runSpeed
    {
        get { return PlayerPrefs.GetFloat("runSpeed", 6); }
        set { PlayerPrefs.SetFloat("runSpeed", value); PlayerPrefs.Save(); }
    }
    public float AtkRadius
    {
        get { return GetMonsterData(stateType, monsterId).atkRadius; }       
    }
    public Vector3 originalScale
    {
        get { return PlayerPrefsTool.GetVector3("originalScale"); }
        set { PlayerPrefsTool.SetVector3("originalScale", value); PlayerPrefsTool.Save(); }
    }
    public float cameraHight
    {
        get { return PlayerPrefs.GetFloat("cameraHight", 2); }
        set { PlayerPrefs.SetFloat("cameraHight", value); PlayerPrefs.Save(); }
    }
    public float cameraDis
    {
        get { return PlayerPrefs.GetFloat("cameraDis", 6); }
        set { PlayerPrefs.SetFloat("cameraDis", value); PlayerPrefs.Save(); }
    }
    public Vector3 PlayerPos
    {
        get { return PlayerPrefsTool.GetVector3("PlayerPos"); }
        set { PlayerPrefsTool.SetVector3("PlayerPos", value); PlayerPrefsTool.Save(); }
    }

    public Vector3 PlayerRos
    {
        get { return PlayerPrefsTool.GetVector3("PlayerRos"); }
        set { PlayerPrefsTool.SetVector3("PlayerRos", value); PlayerPrefsTool.Save(); }
    }

    public string classInfo
    {
        get
        {
            switch (stateType)
            {
                case StateType.Ó×ÊÞ:
                    return "Ó×ÊÞ";                   
                case StateType.ÃÍÊÞ:
                    return "ÃÍÊÞ";                   
                case StateType.»ÄÊÞ:
                    return "»ÄÊÞ";                   
                case StateType.»ÃÊÞ:
                    return "»ÃÊÞ";                   
                case StateType.ÉñÊÞ:
                    return "ÉñÊÞ";                              
            }
            return "";
        }
        
    }
    public string monsterName
    {
        get { return GetMonsterData(stateType, monsterId).name; }
    }
    public string describe
    {
        get { return GetMonsterData(stateType, monsterId).describe; }
    }
    public GameObject prefab
    {
        get { return GetMonsterData(stateType, monsterId).prefab; }      
    }
    public Sprite headPortrait
    {
        get { return GetMonsterData(stateType, monsterId).headPortrait; }      
    }

    [Header("Ó×ÊÞ³Ø")]
    [SerializeField]
    public MonsterPool Y_Pool;
    [Header("ÃÍÊÞ³Ø")]
    [SerializeField]
    public MonsterPool M_Pool;
    [Header("»ÄÊÞ³Ø")]
    [SerializeField]
    public MonsterPool H_Pool;
    [Header("»ÃÊÞ³Ø")]
    [SerializeField]
    public MonsterPool A_Pool;
    [Header("ÉñÊÞ³Ø")]
    [SerializeField]
    public MonsterPool S_Pool;

    public void InitPlayerData(StateType _stateType)
    {       
        switch (_stateType)
        {
            case StateType.Ó×ÊÞ:
                InitData(Y_Pool);
                break;
            case StateType.ÃÍÊÞ:               
                InitData(M_Pool);
                break;
            case StateType.»ÄÊÞ:                
                InitData(H_Pool);
                break;
            case StateType.»ÃÊÞ:               
                InitData(A_Pool);
                break;
            case StateType.ÉñÊÞ:              
                InitData(S_Pool);
                break;           
        }                
    }

    List<int> rateList = new List<int>();
    void InitData(MonsterPool tmpPool)
    {
        rateList.Clear();
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//´´½¨½ÇÉ«Ç°³õÊ¼»¯Íæ¼ÒÊý¾Ý
        {
            lv = 1;
            hpReceiveRate = 0;
            exp = 0;
            maxExp = 60;
            hp = 0;
            atkValue = 0;
            def = 0;
            walkSpeed = 0;
            runSpeed = 0;          
        }
        Debug.Log("³Ø×Ó¹ÖÎïÊýÁ¿:"+ tmpPool.Monsters.Length);
        for (int i = 0; i < tmpPool.Monsters.Length; i++)
        {
            rateList.Add(tmpPool.Monsters[i].rate);
        }       
        monsterId = tmpPool.Monsters[rand(rateList.ToArray(), 100)].monsterId;
        Debug.Log("¹ÖÎïID:" + monsterId);
        hpReceiveRate += tmpPool.hpReceiveRate;
        hp += tmpPool.hp;
        maxHp = hp;
        atkValue += tmpPool.atkValue;
        def += tmpPool.def;
        walkSpeed = tmpPool.walkSpeed;
        runSpeed = tmpPool.runSpeed;
        originalScale = GetMonsterData(stateType, monsterId).originalScale;
        cameraHight = GetMonsterData(stateType, monsterId).cameraHight;
        cameraDis = GetMonsterData(stateType, monsterId).cameraDis;
    }

    public MonsterData GetMonsterData(StateType stateType, MonsterId monsterId)
    {
        MonsterData tmpData=null;
        switch (stateType)
        {
            case StateType.Ó×ÊÞ:
                for (int i = 0; i < Y_Pool.Monsters.Length; i++)
                {
                    if (monsterId == Y_Pool.Monsters[i].monsterId)
                        tmpData = Y_Pool.Monsters[i];
                }
                break;
            case StateType.ÃÍÊÞ:
                for (int i = 0; i < M_Pool.Monsters.Length; i++)
                {
                    if (monsterId == M_Pool.Monsters[i].monsterId)
                        tmpData = M_Pool.Monsters[i];
                }
                break;
            case StateType.»ÄÊÞ:
                for (int i = 0; i < H_Pool.Monsters.Length; i++)
                {
                    if (monsterId == H_Pool.Monsters[i].monsterId)
                        tmpData = H_Pool.Monsters[i];
                }
                break;
            case StateType.»ÃÊÞ:
                for (int i = 0; i < A_Pool.Monsters.Length; i++)
                {
                    if (monsterId == A_Pool.Monsters[i].monsterId)
                        tmpData = A_Pool.Monsters[i];
                }
                break;
            case StateType.ÉñÊÞ:
                for (int i = 0; i < S_Pool.Monsters.Length; i++)
                {
                    if (monsterId == S_Pool.Monsters[i].monsterId)
                        tmpData = S_Pool.Monsters[i];
                }
                break;          
        }
        return tmpData;
    }

    public bool IsCanBig()
    {
        if (lv % 10 == 0 && lv != 50)
            return true;
        else
            return false;
    }

    public void LvUp(int lv)
    {
        if (lv > 50)
            return;
        switch (lv)
        {
            case 2:
                SetProps(50, 6.25f, 7, 2, 100);
                break;
            case 3:
                SetProps(60, 7.5f, 8, 3, 120);
                break;
            case 4:
                SetProps(80, 10f, 10, 3, 144);
                break;
            case 5:
                SetProps(80, 10, 8, 1, 168);
                break;
            case 6:
                SetProps(80, 10, 7, 6, 192);
                break;
            case 7:
                SetProps(90, 11.25f, 9, 3, 222);
                break;
            case 8:
                SetProps(80, 10, 8, 5, 249);
                break;
            case 9:
                SetProps(100, 12.5f, 10, 5, 273);
                break;
            case 10:
                SetProps(220, 27.5f, 28, 7, 300);
                break;
            case 11:
                SetProps(260, 32.5f, 22, 7, 880);
                break;
            case 12:
                SetProps(250, 31.25f, 27, 8, 950);
                break;
            case 13:
                SetProps(240, 30f, 25, 7, 1060);
                break;
            case 14:
                SetProps(210, 26.25f, 24, 9, 1130);
                break;
            case 15:
                SetProps(250, 31.25f, 22, 6, 1210);
                break;
            case 16:
                SetProps(250, 31.25f, 22, 8, 1330);
                break;
            case 17:
                SetProps(250, 31.25f, 22, 8, 1410);
                break;
            case 18:
                SetProps(230, 28.75f, 20, 6, 1490);
                break;
            case 19:
                SetProps(250, 31.25f, 19, 9, 1540);
                break;
            case 20:
                SetProps(420, 52.5f, 48, 18, 1600);
                break;
            case 21:
                SetProps(480, 60, 47, 18, 3400);
                break;
            case 22:
                SetProps(540, 67.5f, 54, 19, 3710);
                break;
            case 23:
                SetProps(460, 57.5f, 52, 14, 4050);
                break;
            case 24:
                SetProps(530, 66.25f, 49, 16, 4485);
                break;
            case 25:
                SetProps(480, 60, 49, 18, 4820);
                break;
            case 26:
                SetProps(470, 58.75f, 48, 17, 5160);
                break;
            case 27:
                SetProps(490, 61.25f, 52, 18, 5520);
                break;
            case 28:
                SetProps(470, 58.75f, 47, 17, 5910);
                break;
            case 29:
                SetProps(530, 66.25f, 53, 20, 6320);
                break;
            case 30:
                SetProps(1020, 127.5f, 130, 35, 6800);
                break;
            case 31:
                SetProps(1070, 133.5f, 122, 41, 10200);
                break;
            case 32:
                SetProps(1060, 132.5f, 121, 47, 11450);
                break;
            case 33:
                SetProps(1040, 130f, 122, 48, 12600);
                break;
            case 34:
                SetProps(1080, 135, 133, 47, 14010);
                break;
            case 35:
                SetProps(1140, 142.5f, 144, 44, 15300);
                break;
            case 36:
                SetProps(1130, 141.25f, 163, 49, 16500);
                break;
            case 37:
                SetProps(1160, 145, 127, 50, 17850);
                break;
            case 38:
                SetProps(1170, 146.25f, 126, 49, 19200);
                break;
            case 39:
                SetProps(1370, 171.25f, 151, 45, 20130);
                break;
            case 40:
                SetProps(2410, 301.25f, 291, 127, 21300);
                break;
            case 41:
                SetProps(2370, 296.25f, 340, 128, 35000);
                break;
            case 42:
                SetProps(2350, 293.25f, 270, 130, 38500);
                break;
            case 43:
                SetProps(2340, 292.5f, 282, 130, 42000);
                break;
            case 44:
                SetProps(2310, 288.75f, 274, 120, 45500);
                break;
            case 45:
                SetProps(2420, 302.5f, 280, 123, 49000);
                break;
            case 46:
                SetProps(2555, 319.25f, 286, 132, 52500);
                break;
            case 47:
                SetProps(2645, 330.25f, 284, 125, 56000);
                break;
            case 48:
                SetProps(2490, 311.25f, 258, 150, 64500);
                break;
            case 49:
                SetProps(2660, 333.5f, 256, 240, 70000);
                break;
        }
        //EditorUtility.SetDirty(instance);
       // AssetDatabase.SaveAssets();
    }

    void SetProps(float _hp, float _hpReceiveRate, float _atk, float _def, float _maxExp)
    {
        exp = 0;
        maxHp += _hp;
        hp = maxHp;
        hpReceiveRate += _hpReceiveRate;
        atkValue += _atk;
        def += _def;
        maxExp = _maxExp;
    }  
   
    int rand(int[] rate, int total)
    {
        int r = UnityEngine.Random.Range(1, total + 1);
        int t = 0;
        for (int i = 0; i < rate.Length; i++)
        {
            t += rate[i];
            if (r < t)
            {
                return i;
            }
        }
        return 0;
    }    
}

[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//ÀàÐÍ
    public string name;   //Ãû×Ö   
    public string describe;//ÃèÊö
    public int rate;//·õ»¯¸ÅÂÊ
    public Vector3 originalScale;
    public float cameraHight;
    public float atkRadius;
    public float cameraDis;
    [ShowAssetPreview(64, 64)]
    public Sprite headPortrait;
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//Ä£ÐÍ
}

[Serializable]
public class MonsterPool
{
    [Header("»ù´¡ÊôÐÔ")]
    public StateType stateType;//½×¶Î   
    public float hp;//³õÊ¼ÑªÁ¿
    public float hpReceiveRate;//»Ö¸´ËÙ¶È
    public float atkValue;//¹¥»÷Á¦
    public float def;//·ÀÓù
    public float walkSpeed;//ÒÆ¶¯ËÙ¶È
    public float runSpeed;//±¼ÅÜËÙ¶È   
    public MonsterData[] Monsters;   
}