using NaughtyAttributes;
using System;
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
        get { return PlayerPrefs.GetFloat("maxExp", 80); }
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
    public float runSpeed
    {
        get { return PlayerPrefs.GetFloat("runSpeed", 6); }
        set { PlayerPrefs.SetFloat("runSpeed", value); PlayerPrefs.Save(); }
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

    public float cameraOffset
    {
        get { return PlayerPrefs.GetFloat("cameraOffset", 2); }
        set { PlayerPrefs.SetFloat("cameraOffset", value); PlayerPrefs.Save(); }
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
    public float skillCd
    {
        get { return GetMonsterData(stateType, monsterId).skillCd; }
    }
    public GameObject prefab
    {
        get { return GetMonsterData(stateType, monsterId).prefab; }      
    }
    public GameObject skill
    {
        get { return GetMonsterData(stateType, monsterId).skill; }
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
    public void InitPlayerData(StateType _stateType, int index)
    {
        switch (_stateType)
        {
            case StateType.Ó×ÊÞ:
                InitData(Y_Pool, index);
                break;
            case StateType.ÃÍÊÞ:
                InitData(M_Pool, index);
                break;
            case StateType.»ÄÊÞ:
                InitData(H_Pool, index);
                break;
            case StateType.»ÃÊÞ:
                InitData(A_Pool, index);
                break;
            case StateType.ÉñÊÞ:
                InitData(S_Pool, index);
                break;
        }
    }
  
    void InitData(MonsterPool tmpPool,int index)
    {       
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//´´½¨½ÇÉ«Ç°³õÊ¼»¯Íæ¼ÒÊý¾Ý
        {
            lv = 10;
            hpReceiveRate = 0;
            exp = 0;
            maxExp = 80;
            hp = 0;
            atkValue = 0;
            def = 0;          
            runSpeed = 0;          
        }              
        monsterId = tmpPool.Monsters[index].monsterId;
        hpReceiveRate += GetMonsterData(stateType, monsterId).hpReceiveRate;
        hp += GetMonsterData(stateType, monsterId).hp;
        maxHp = hp;
        atkValue += GetMonsterData(stateType, monsterId).atkValue;
        def += GetMonsterData(stateType, monsterId).def;      
        runSpeed = GetMonsterData(stateType, monsterId).runSpeed;
        originalScale = GetMonsterData(stateType, monsterId).originalScale;
        cameraHight = GetMonsterData(stateType, monsterId).cameraHight;
        cameraDis = GetMonsterData(stateType, monsterId).cameraDis;
        cameraOffset = GetMonsterData(stateType, monsterId).cameraOffset;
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

    public bool IsCanBig(int lv)
    {
        if (lv >= 10 && lv <= 19)
        {
            if (stateType == StateType.Ó×ÊÞ)
                return true;
            else
                return false;
        }
        else if (lv >= 20 && lv <= 29)
        {
            if (stateType == StateType.Ó×ÊÞ || stateType == StateType.ÃÍÊÞ)
                return true;
            else
                return false;
        }
        else if (lv >= 30 && lv <= 39)
        {
            if (stateType == StateType.Ó×ÊÞ || stateType == StateType.ÃÍÊÞ || stateType == StateType.»ÄÊÞ)
                return true;
            else
                return false;
        }
        else if (lv >= 40)
        {
            if (stateType == StateType.Ó×ÊÞ || stateType == StateType.ÃÍÊÞ || stateType == StateType.»ÄÊÞ || stateType == StateType.»ÃÊÞ)
                return true;
            else
                return false;
        }
        else
            return false;       
    }

    public void LvUp(int lv, bool isSetExp = false)
    {
        SceneCtrl.Instance.LvEvent(lv);
        if (lv > 50)
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            ADManager._instance.onEvent("level50");
            SetProps(2800, 350f, 283, 260, 9500 * (lv - 50), isSetExp);
            return;
        }
        switch (lv)
        {
            case 2:
                SetProps(50, 6.25f, 5, 2, 100, isSetExp);
                ADManager._instance.onEvent("level2");
                break;
            case 3:
                SetProps(60, 7.5f, 6, 3, 130, isSetExp);
                break;
            case 4:
                SetProps(80, 10f, 8, 3, 152, isSetExp);
                break;
            case 5:
                SetProps(80, 10, 6, 1, 178, isSetExp);
                ADManager._instance.onEvent("level5");
                break;
            case 6:
                SetProps(80, 10, 5, 6, 205, isSetExp);
                break;
            case 7:
                SetProps(90, 11.25f, 7, 3, 235, isSetExp);
                break;
            case 8:
                SetProps(80, 10, 6, 5, 255, isSetExp);
                break;
            case 9:
                SetProps(100, 12.5f, 8, 5, 320, isSetExp);
                break;
            case 10:
                SetProps(180, 27.5f, 23, 7, 550, isSetExp);
                ADManager._instance.onEvent("level10");
                break;
            case 11:
                SetProps(200, 32.5f, 18, 7, 640, isSetExp);
                break;
            case 12:
                SetProps(190, 31.25f, 22, 8, 790, isSetExp);
                break;
            case 13:
                SetProps(190, 30f, 21, 7, 840, isSetExp);
                break;
            case 14:
                SetProps(170, 26.25f, 19, 9, 960, isSetExp);
                break;
            case 15:
                SetProps(190, 31.25f, 18, 6, 1060, isSetExp);
                ADManager._instance.onEvent("level15");
                break;
            case 16:
                SetProps(200, 31.25f, 18, 8, 1146, isSetExp);
                break;
            case 17:
                SetProps(190, 31.25f, 18, 8, 1233, isSetExp);
                break;
            case 18:
                SetProps(170, 28.75f, 16, 6, 1321, isSetExp);
                break;
            case 19:
                SetProps(210, 31.25f, 15, 9, 1440, isSetExp);
                break;
            case 20:
                SetProps(310, 52.5f, 40, 18, 1700, isSetExp);
                ADManager._instance.onEvent("level20");
                break;
            case 21:
                SetProps(300, 60, 39, 18, 1860, isSetExp);
                break;
            case 22:
                SetProps(360, 67.5f, 45, 19, 2090, isSetExp);
                break;
            case 23:
                SetProps(240, 57.5f, 43, 14, 2320, isSetExp);
                break;
            case 24:
                SetProps(360, 66.25f, 40, 16, 2440, isSetExp);
                break;
            case 25:
                SetProps(340, 60, 40, 18, 2575, isSetExp);
                ADManager._instance.onEvent("level25");
                break;
            case 26:
                SetProps(300, 58.75f, 39, 17, 2740, isSetExp);
                break;
            case 27:
                SetProps(320, 61.25f, 43, 18, 2926, isSetExp);
                break;
            case 28:
                SetProps(310, 58.75f, 38, 17, 3090, isSetExp);
                break;
            case 29:
                SetProps(380, 66.25f, 43, 20, 3220, isSetExp);
                break;
            case 30:
                SetProps(620, 127.5f, 104, 35, 3494, isSetExp);
                ADManager._instance.onEvent("level30");
                break;
            case 31:
                SetProps(620, 133.5f, 102, 41, 3726, isSetExp);
                break;
            case 32:
                SetProps(590, 132.5f, 99, 47, 4040, isSetExp);
                break;
            case 33:
                SetProps(630, 130f, 100, 48, 4313, isSetExp);
                break;
            case 34:
                SetProps(630, 135, 106, 47, 4586, isSetExp);
                break;
            case 35:
                SetProps(690, 142.5f, 113, 44, 4860, isSetExp);
                ADManager._instance.onEvent("level35");
                break;
            case 36:
                SetProps(680, 141.25f, 124, 49, 5132, isSetExp);
                break;
            case 37:
                SetProps(710, 145, 108, 50, 5405, isSetExp);
                break;
            case 38:
                SetProps(720, 146.25f, 107, 49, 5678, isSetExp);
                break;
            case 39:
                SetProps(920, 171.25f, 121, 45, 5951, isSetExp);
                break;
            case 40:
                SetProps(1310, 301.25f, 243, 127, 6440, isSetExp);
                ADManager._instance.onEvent("level40");
                break;
            case 41:
                SetProps(1270, 296.25f, 274, 128, 7440, isSetExp);
                break;
            case 42:
                SetProps(1250, 293.25f, 216, 130, 7800, isSetExp);
                break;
            case 43:
                SetProps(1240, 292.5f, 226, 130, 8160, isSetExp);
                break;
            case 44:
                SetProps(1210, 288.75f, 220, 120, 8520, isSetExp);
                break;
            case 45:
                SetProps(1320, 302.5f, 224, 123, 8880, isSetExp);
                ADManager._instance.onEvent("level45");
                break;
            case 46:
                SetProps(1455, 319.25f, 230, 132, 9240, isSetExp);
                break;
            case 47:
                SetProps(1545, 330.25f, 228, 125, 9600, isSetExp);
                break;
            case 48:
                SetProps(1490, 311.25f, 208, 150, 10320, isSetExp);
                break;
            case 49:
                SetProps(1460, 333.5f, 206, 240, 11520, isSetExp);
                break;
        }
    }

    void SetProps(float _hp, float _hpReceiveRate, float _atk, float _def, float _maxExp, bool isSetExp = false)
    {
        if (isSetExp == false)
        {
            maxHp += _hp;
            hp = maxHp;
            hpReceiveRate += _hpReceiveRate;
            atkValue += _atk;
            def += _def;          
        }
        maxExp = _maxExp;
    }    
}

[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//ÀàÐÍ
    public string name;   //Ãû×Ö   
    public string describe;//ÃèÊö    
    public float hp;//³õÊ¼ÑªÁ¿
    public float hpReceiveRate;//»Ö¸´ËÙ¶È
    public float atkValue;//¹¥»÷Á¦
    public float def;//·ÀÓù   
    public float runSpeed;//±¼ÅÜËÙ¶È  
    public Vector3 originalScale;//³õÊ¼±ÈÀý´óÐ¡   
    public float cameraHight; //Ïà»ú¸ß¶È  
    public float cameraDis;//Ïà»ú¾àÀë
    public float cameraOffset;//Ïà»úÆ«ÒÆÖµ
    [ShowAssetPreview(32, 32)]
    public Sprite headPortrait;//¹ÖÎïÍ·Ïñ
    [ShowAssetPreview(32, 32)]
    public GameObject prefab;//Ä£ÐÍ
    [ShowAssetPreview(32, 32)]
    public GameObject skill;//¼¼ÄÜ   
    public string skillDesc;//¼¼ÄÜ½éÉÜ
    public float skillCd;//¼¼ÄÜCD 
}

[Serializable]
public class MonsterPool
{
    [Header("»ù´¡ÊôÐÔ")]
    public StateType stateType;//½×¶Î   
    public MonsterData[] Monsters;   
}