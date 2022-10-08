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

    public float skillDamage
    {
        get { return PlayerPrefs.GetFloat("skillDamage", 1); }
        set { PlayerPrefs.SetFloat("skillDamage", value); PlayerPrefs.Save(); }
    }

    public float skillCD;
    //{
    //    get { return PlayerPrefs.GetFloat("skillCD", 5); }
    //    set { PlayerPrefs.SetFloat("skillCD", value); PlayerPrefs.Save(); }
    //}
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
            lv = 40;
            hpReceiveRate = 0;
            exp = 0;
            maxExp = 80;
            hp = 0;
            atkValue = 50000;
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
        skillCD = GetMonsterData(stateType, monsterId).skillCd;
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
        if (lv >= 50 && lv % 10 == 0)
            return true;
        else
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
            else if (lv >= 40 && lv <= 49)
            {
                if (stateType == StateType.Ó×ÊÞ || stateType == StateType.ÃÍÊÞ || stateType == StateType.»ÄÊÞ || stateType == StateType.»ÃÊÞ)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }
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
            SetProps(600, 350f, 130, 60, 11000, isSetExp);
            return;
        }
        switch (lv)
        {
            case 2:
                SetProps(55, 6.25f, 5, 3, 100, isSetExp);
                ADManager._instance.onEvent("level2");
                break;
            case 3:
                SetProps(55, 7.5f, 5, 3, 130, isSetExp);
                break;
            case 4:
                SetProps(55, 10f, 5, 3, 152, isSetExp);
                break;
            case 5:
                SetProps(55, 10, 5, 3, 178, isSetExp);
                ADManager._instance.onEvent("level5");
                break;
            case 6:
                SetProps(55, 10, 5, 3, 205, isSetExp);
                break;
            case 7:
                SetProps(55, 11.25f, 5, 3, 235, isSetExp);
                break;
            case 8:
                SetProps(55, 10, 5, 3, 255, isSetExp);
                break;
            case 9:
                SetProps(55, 12.5f, 5, 3, 320, isSetExp);
                break;
            case 10:
                SetProps(55, 27.5f, 5, 3, 550, isSetExp);
                ADManager._instance.onEvent("level10");
                break;
            case 11:
                SetProps(120, 32.5f, 12, 6, 640, isSetExp);
                break;
            case 12:
                SetProps(120, 31.25f, 12, 6, 640, isSetExp);
                break;
            case 13:
                SetProps(120, 30f, 12, 6, 840, isSetExp);
                break;
            case 14:
                SetProps(120, 26.25f, 12, 6, 960, isSetExp);
                break;
            case 15:
                SetProps(120, 31.25f, 12, 6, 1060, isSetExp);
                ADManager._instance.onEvent("level15");
                break;
            case 16:
                SetProps(120, 31.25f, 12, 6, 1146, isSetExp);
                break;
            case 17:
                SetProps(120, 31.25f, 12, 6, 1233, isSetExp);
                break;
            case 18:
                SetProps(120, 28.75f, 12, 6, 1321, isSetExp);
                break;
            case 19:
                SetProps(120, 31.25f, 15, 6, 1440, isSetExp);
                break;
            case 20:
                SetProps(120, 52.5f, 15, 6, 1700, isSetExp);
                ADManager._instance.onEvent("level20");
                break;
            case 21:
                SetProps(200, 60, 25, 15, 1860, isSetExp);
                break;
            case 22:
                SetProps(200, 67.5f, 25, 15, 2090, isSetExp);
                break;
            case 23:
                SetProps(200, 57.5f, 25, 15, 2320, isSetExp);
                break;
            case 24:
                SetProps(200, 66.25f, 25, 15, 2440, isSetExp);
                break;
            case 25:
                SetProps(200, 60, 25, 15, 2575, isSetExp);
                ADManager._instance.onEvent("level25");
                break;
            case 26:
                SetProps(200, 58.75f, 25, 15, 2740, isSetExp);
                break;
            case 27:
                SetProps(200, 61.25f, 25, 15, 2926, isSetExp);
                break;
            case 28:
                SetProps(200, 58.75f, 25, 15, 3090, isSetExp);
                break;
            case 29:
                SetProps(200, 66.25f, 25, 15, 3220, isSetExp);
                break;
            case 30:
                SetProps(200, 127.5f, 25, 15, 3494, isSetExp);
                ADManager._instance.onEvent("level30");
                break;
            case 31:
                SetProps(350, 133.5f, 55, 35, 3726, isSetExp);
                break;
            case 32:
                SetProps(350, 132.5f, 55, 35, 4040, isSetExp);
                break;
            case 33:
                SetProps(350, 130f, 55, 35, 4313, isSetExp);
                break;
            case 34:
                SetProps(350, 135, 55, 35, 4586, isSetExp);
                break;
            case 35:
                SetProps(350, 142.5f, 55, 35, 4860, isSetExp);
                ADManager._instance.onEvent("level35");
                break;
            case 36:
                SetProps(350, 141.25f, 55, 35, 5132, isSetExp);
                break;
            case 37:
                SetProps(350, 145, 55, 35, 5405, isSetExp);
                break;
            case 38:
                SetProps(350, 146.25f, 55, 35, 5678, isSetExp);
                break;
            case 39:
                SetProps(350, 171.25f, 55, 35, 5951, isSetExp);
                break;
            case 40:
                SetProps(350, 301.25f, 55, 35, 6440, isSetExp);
                ADManager._instance.onEvent("level40");
                break;
            case 41:
                SetProps(600, 296.25f, 130, 60, 7440, isSetExp);
                break;
            case 42:
                SetProps(600, 293.25f, 130, 60, 7800, isSetExp);
                break;
            case 43:
                SetProps(600, 292.5f, 130, 60, 8160, isSetExp);
                break;
            case 44:
                SetProps(600, 288.75f, 130, 60, 8520, isSetExp);
                break;
            case 45:
                SetProps(600, 302.5f, 130, 60, 8880, isSetExp);
                ADManager._instance.onEvent("level45");
                break;
            case 46:
                SetProps(600, 319.25f, 130, 60, 9240, isSetExp);
                break;
            case 47:
                SetProps(600, 330.25f, 130, 60, 9600, isSetExp);
                break;
            case 48:
                SetProps(600, 311.25f, 130, 60, 10320, isSetExp);
                break;
            case 49:
                SetProps(600, 333.5f, 130, 60, 11520, isSetExp);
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

