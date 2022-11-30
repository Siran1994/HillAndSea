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
    public float skillCD;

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
    public int coin
    {
        get { return PlayerPrefs.GetInt("coin", 0); }
        set { PlayerPrefs.SetInt("coin", value); PlayerPrefs.Save(); }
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
    public float runSpeed
    {
        get { return PlayerPrefs.GetFloat("runSpeed", 6); }
        set { PlayerPrefs.SetFloat("runSpeed", value); PlayerPrefs.Save(); }
    }   
    public float originalScale
    {
        get { return PlayerPrefsTool.GetFloat("originalScale"); }
        set { PlayerPrefsTool.SetFloat("originalScale", value); PlayerPrefsTool.Save(); }
    }
    public float gdModeScale
    {
        get { return PlayerPrefsTool.GetFloat("gdModeScale"); }
        set { PlayerPrefsTool.SetFloat("gdModeScale", value); PlayerPrefsTool.Save(); }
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
                case StateType.”◊ ﬁ:
                    return "”◊ ﬁ";                   
                case StateType.√Õ ﬁ:
                    return "√Õ ﬁ";                   
                case StateType.ªƒ ﬁ:
                    return "ªƒ ﬁ";                   
                case StateType.ª√ ﬁ:
                    return "ª√ ﬁ";                   
                case StateType.…Ò ﬁ:
                    return "…Ò ﬁ";
                case StateType.’Ê¡È:
                    return "’Ê¡È";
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

    [Header("”◊ ﬁ≥ÿ")]
    [SerializeField]
    public MonsterPool Y_Pool;
    [Header("√Õ ﬁ≥ÿ")]
    [SerializeField]
    public MonsterPool M_Pool;
    [Header("ªƒ ﬁ≥ÿ")]
    [SerializeField]
    public MonsterPool H_Pool;
    [Header("ª√ ﬁ≥ÿ")]
    [SerializeField]
    public MonsterPool A_Pool;
    [Header("…Ò ﬁ≥ÿ")]
    [SerializeField]
    public MonsterPool S_Pool;
    [Header("’Ê¡È≥ÿ")]
    [SerializeField]
    public MonsterPool Z_Pool;
    public void InitPlayerData(StateType _stateType, int index)
    {
        switch (_stateType)
        {
            case StateType.”◊ ﬁ:
                InitData(Y_Pool, index);
                break;
            case StateType.√Õ ﬁ:
                InitData(M_Pool, index);
                break;
            case StateType.ªƒ ﬁ:
                InitData(H_Pool, index);
                break;
            case StateType.ª√ ﬁ:
                InitData(A_Pool, index);
                break;
            case StateType.…Ò ﬁ:
                InitData(S_Pool, index);
                break;
            case StateType.’Ê¡È:
                InitData(Z_Pool, index);
                break;
        }
    }  
    void InitData(MonsterPool tmpPool,int index)
    {       
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//¥¥Ω®Ω«…´«∞≥ı ºªØÕÊº“ ˝æ›
        {
            lv = 50;
            hpReceiveRate = 0;
            exp = 0;
            maxExp = 80;
            hp = 0;
            atkValue = 500000;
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
        gdModeScale = GetMonsterData(stateType, monsterId).gdModeScale;
        cameraHight = GetMonsterData(stateType, monsterId).cameraHight;
        cameraDis = GetMonsterData(stateType, monsterId).cameraDis;
        cameraOffset = GetMonsterData(stateType, monsterId).cameraOffset;
        skillCD = skillCd;
        EggTable.Instance.SetClipCount(tmpPool.Monsters[index].name, EggTable.Instance.GetClipMaxCountByName(tmpPool.Monsters[index].name));
    }   

    public MonsterData GetMonsterData(StateType stateType, MonsterId monsterId)
    {
        MonsterData tmpData = null;       
        switch (stateType)
        {
            case StateType.”◊ ﬁ:
                for (int i = 0; i < Y_Pool.Monsters.Length; i++)
                {
                    if (monsterId == Y_Pool.Monsters[i].monsterId)
                        tmpData = Y_Pool.Monsters[i];
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.◊¶Õ‹;
                    tmpData = Y_Pool.Monsters[0];
                    originalScale = 4;
                }                    
                break;
            case StateType.√Õ ﬁ:
                for (int i = 0; i < M_Pool.Monsters.Length; i++)
                {
                    if (monsterId == M_Pool.Monsters[i].monsterId)
                        tmpData = M_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.º¶…ﬂ ﬁ;
                    tmpData = M_Pool.Monsters[0];
                    originalScale = 1;
                }                    
                break;
            case StateType.ªƒ ﬁ:
                for (int i = 0; i < H_Pool.Monsters.Length; i++)
                {
                    if (monsterId == H_Pool.Monsters[i].monsterId)
                        tmpData = H_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.“Ìª¢;
                    tmpData = H_Pool.Monsters[0];
                    originalScale = 1.3f;
                }                    
                break;
            case StateType.ª√ ﬁ:
                for (int i = 0; i < A_Pool.Monsters.Length; i++)
                {
                    if (monsterId == A_Pool.Monsters[i].monsterId)
                        tmpData = A_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.Û¶–∑;
                    tmpData = A_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.…Ò ﬁ:
                for (int i = 0; i < S_Pool.Monsters.Length; i++)
                {
                    if (monsterId == S_Pool.Monsters[i].monsterId)
                        tmpData = S_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.˜¢≈£;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.’Ê¡È:
                for (int i = 0; i < Z_Pool.Monsters.Length; i++)
                {                                
                    if (monsterId == Z_Pool.Monsters[i].monsterId)
                        tmpData = Z_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.ªÏ„Á;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
        }       
        return tmpData;
    }

    public bool IsCanBig(int lv)
    {  
        if (lv >= 60 && lv % 10 == 0)
            return true;
        else
        {
#if UNITY_EDITOR
            if (lv >= 10 && lv <= 19)
            {
                if (stateType == StateType.”◊ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv >= 20 && lv <= 29)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv >= 30 && lv <= 39)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv >= 40 && lv <= 49)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ || stateType == StateType.ª√ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv >= 50 && lv <= 59)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ || stateType == StateType.ª√ ﬁ || stateType == StateType.…Ò ﬁ)
                    return true;
                else
                    return false;
            }
            else
                return false;
#elif UNITY_ANDROID
       if (lv == 10)
            {
                if (stateType == StateType.”◊ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv == 20)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv == 30)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv == 40)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ || stateType == StateType.ª√ ﬁ)
                    return true;
                else
                    return false;
            }
            else if (lv == 50)
            {
                if (stateType == StateType.”◊ ﬁ || stateType == StateType.√Õ ﬁ || stateType == StateType.ªƒ ﬁ || stateType == StateType.ª√ ﬁ || stateType == StateType.…Ò ﬁ)
                    return true;
                else
                    return false;
            }
            else
                return false;
#endif
        }
    }

    public void LvUp(int lv, bool isSetExp = false)
    {
        SceneCtrl.Instance.LvEvent(lv);
        if (lv > 60)
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            PlayerPrefs.SetInt("FoxIsDead", 0);          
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
            case 50:
                SetProps(900, 366.25f, 250, 95, 12550, isSetExp);
                ADManager._instance.onEvent("level50");
                break;
            case 51:
                SetProps(900, 369.25f, 250, 95, 13550, isSetExp);
                break;
            case 52:
                SetProps(900, 370.25f, 250, 95, 14590, isSetExp);
                break;
            case 53:
                SetProps(900, 388.5f, 250, 95, 15890, isSetExp);
                break;
            case 54:
                SetProps(900, 370.75f, 250, 95, 16780, isSetExp);
                break;
            case 55:
                SetProps(900, 360.5f, 250, 95, 17990, isSetExp);              
                break;
            case 56:
                SetProps(900, 380.25f, 250, 95, 18880, isSetExp);
                break;
            case 57:
                SetProps(900, 375.25f, 250, 95, 19970, isSetExp);
                break;
            case 58:
                SetProps(900, 365.25f, 250, 95, 20860, isSetExp);
                break;
            case 59:
                SetProps(900, 390.5f, 250, 95, 21520, isSetExp);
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