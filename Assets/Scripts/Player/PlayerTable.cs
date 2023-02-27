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
    public float skillCD;

    [ShowAssetPreview(16, 16)]
    public Sprite[] ArmorIcons;

    public float BigHitRate = 0.15f;//±©»÷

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
    public int exp
    {
        get { return PlayerPrefs.GetInt("exp", 0); }
        set { PlayerPrefs.SetInt("exp", value); PlayerPrefs.Save(); }
    }
    public int maxExp
    {
        get { return PlayerPrefs.GetInt("maxExp", 80); }
        set { PlayerPrefs.SetInt("maxExp", value); PlayerPrefs.Save(); }
    }
    public int hp
    {
        get { return PlayerPrefs.GetInt("hp", 0); }
        set { PlayerPrefs.SetInt("hp", value); PlayerPrefs.Save(); }
    }
    public int maxHp
    {
        get { return PlayerPrefs.GetInt("maxHp", 0); }
        set { PlayerPrefs.SetInt("maxHp", value); PlayerPrefs.Save(); }
    }
    public int atkValue
    {
        get { return PlayerPrefs.GetInt("atkValue", 0); }
        set { PlayerPrefs.SetInt("atkValue", value); PlayerPrefs.Save(); }
    }
    public int def
    {
        get { return PlayerPrefs.GetInt("def", 0); }
        set { PlayerPrefs.SetInt("def", value); PlayerPrefs.Save(); }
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
                case StateType.ÕæÁé:
                    return "ÕæÁé";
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
    public ArmorType armorType
    {
        get { return GetMonsterData(stateType, monsterId).armorType; }
    }
    public Sprite GetArmorTypeIcon(ArmorType armorType) 
    {
        return ArmorIcons[(int)armorType];
    }
    Color color;
    public Color GetColorByArmorType(ArmorType armorType)
    {       
        switch (armorType)
        {
            case ArmorType.½ð:                
                ColorUtility.TryParseHtmlString("#ffdb51", out color);
                break;
            case ArmorType.Ä¾:
                ColorUtility.TryParseHtmlString("#2bda22", out color);               
                break;
            case ArmorType.Ë®:
                ColorUtility.TryParseHtmlString("#34c9fe", out color);
                break;
            case ArmorType.»ð:
                ColorUtility.TryParseHtmlString("#e74924", out color);
                break;
            case ArmorType.ÍÁ:
                ColorUtility.TryParseHtmlString("#9d6400", out color);
                break;          
        }
        return color;
    }
    public float GetDamageRate(ArmorType self, ArmorType target)
    {
        float damage = 1;
        switch (self)
        {
            case ArmorType.½ð:
                if (target == ArmorType.½ð || target == ArmorType.Ë® || target == ArmorType.ÍÁ)
                    damage = 1;
                else if (target == ArmorType.Ä¾)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.Ä¾:
                if (target == ArmorType.Ä¾ || target == ArmorType.Ë® || target == ArmorType.»ð)
                    damage = 1;
                else if (target == ArmorType.ÍÁ)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.Ë®:
                if (target == ArmorType.Ë® || target == ArmorType.½ð || target == ArmorType.Ä¾)
                    damage = 1;
                else if (target == ArmorType.»ð)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.»ð:
                if (target == ArmorType.»ð || target == ArmorType.Ä¾ || target == ArmorType.ÍÁ)
                    damage = 1;
                else if (target == ArmorType.½ð)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.ÍÁ:
                if (target == ArmorType.ÍÁ || target == ArmorType.½ð || target == ArmorType.»ð)
                    damage = 1;
                else if (target == ArmorType.Ë®)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
        }
        return damage;
    }

    public bool isBigHit()
    {
        if (UnityEngine.Random.Range(0, 100) <= BigHitRate * 100)
            return true;
        else
            return false;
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
    [Header("ÕæÁé³Ø")]
    [SerializeField]
    public MonsterPool Z_Pool;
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
            case StateType.ÕæÁé:
                InitData(Z_Pool, index);
                break;
        }
    }  
    void InitData(MonsterPool tmpPool,int index)
    {       
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//´´½¨½ÇÉ«Ç°³õÊ¼»¯Íæ¼ÒÊý¾Ý
        {
#if UNITY_EDITOR
            lv = 50;
            exp = 0;
            maxExp = 80;
            maxHp = 100000;
            hp = 0;
            atkValue = 500;
            def = 0;
            runSpeed = 0;
#else
          lv = 1;         
            exp = 0;
            maxExp = 80;
            maxHp = 0;
            hp = 0;
            atkValue = 0;
            def = 0;          
            runSpeed = 0;   
#endif
        }
        monsterId = tmpPool.Monsters[index].monsterId;
        MonsterData monsterData = GetMonsterData(stateType, monsterId);
        hp += monsterData.hp;
        maxHp += monsterData.hp;
        atkValue += monsterData.atkValue;
        def += monsterData.def;
        runSpeed = tmpPool.runSpeed;
        originalScale = monsterData.originalScale;
        gdModeScale = monsterData.gdModeScale;
        cameraHight = monsterData.cameraHight;
        cameraDis = monsterData.cameraDis;
        cameraOffset = monsterData.cameraOffset;
        skillCD = skillCd;
        PlayerPrefs.SetInt(tmpPool.Monsters[index].name + "UnLocked", 1);        
    }   
    public MonsterData GetMonsterData(StateType stateType, MonsterId monsterId)
    {
        MonsterData tmpData = null;       
        switch (stateType)
        {
            case StateType.Ó×ÊÞ:
                for (int i = 0; i < Y_Pool.Monsters.Length; i++)
                {
                    if (monsterId == Y_Pool.Monsters[i].monsterId)
                        tmpData = Y_Pool.Monsters[i];
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.×¦ÍÜ;
                    tmpData = Y_Pool.Monsters[0];
                    originalScale = 4;
                }                    
                break;
            case StateType.ÃÍÊÞ:
                for (int i = 0; i < M_Pool.Monsters.Length; i++)
                {
                    if (monsterId == M_Pool.Monsters[i].monsterId)
                        tmpData = M_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.¼¦ÉßÊÞ;
                    tmpData = M_Pool.Monsters[0];
                    originalScale = 1;
                }                    
                break;
            case StateType.»ÄÊÞ:
                for (int i = 0; i < H_Pool.Monsters.Length; i++)
                {
                    if (monsterId == H_Pool.Monsters[i].monsterId)
                        tmpData = H_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.Òí»¢;
                    tmpData = H_Pool.Monsters[0];
                    originalScale = 1.3f;
                }                    
                break;
            case StateType.»ÃÊÞ:
                for (int i = 0; i < A_Pool.Monsters.Length; i++)
                {
                    if (monsterId == A_Pool.Monsters[i].monsterId)
                        tmpData = A_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.ó¦Ð·;
                    tmpData = A_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.ÉñÊÞ:
                for (int i = 0; i < S_Pool.Monsters.Length; i++)
                {
                    if (monsterId == S_Pool.Monsters[i].monsterId)
                        tmpData = S_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.÷¢Å£;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.ÕæÁé:
                for (int i = 0; i < Z_Pool.Monsters.Length; i++)
                {                                
                    if (monsterId == Z_Pool.Monsters[i].monsterId)
                        tmpData = Z_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.»ìãç;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
        }       
        return tmpData;
    }

    public bool IsCanBig(int lv)
    {
        if (lv % 10 == 0 && stateType < StateType.ÕæÁé && lv < 60)
            return true;
        else
            return false;
    }

    public void LvUp(int lv, bool isSetExp = false)
    {
        SceneCtrl.Instance.LvEvent(lv);
        LvTaskCheck(lv);       
        if (lv > 99)
        {
            SetProps(600, 130, 60, 150000 + 5000 * (lv - 99), isSetExp);
            return;
        }
        switch (lv)
        {
            case 2:
                SetProps(55, 5, 3, 115, isSetExp);
                ADManager._instance.onEvent("level2");
                break;
            case 3:
                SetProps(55, 5, 3, 149, isSetExp);
                break;
            case 4:
                SetProps(55, 5, 3, 174, isSetExp);
                break;
            case 5:
                SetProps(55, 5, 3, 204, isSetExp);
                ADManager._instance.onEvent("level5");
                break;
            case 6:
                SetProps(55, 5, 3, 235, isSetExp);
                break;
            case 7:
                SetProps(55, 5, 3, 290, isSetExp);
                break;
            case 8:
                SetProps(55, 5, 3, 368, isSetExp);
                break;
            case 9:
                SetProps(55, 5, 3, 632, isSetExp);
                break;
            case 10:
                SetProps(55, 5, 3, 736, isSetExp);
                ADManager._instance.onEvent("level10");               
                break;
            case 11:
                SetProps(110, 12, 6, 800, isSetExp);
                break;
            case 12:
                SetProps(110, 12, 6, 966, isSetExp);
                break;
            case 13:
                SetProps(110, 12, 6, 1104, isSetExp);
                break;
            case 14:
                SetProps(110, 12, 6, 1219, isSetExp);
                break;
            case 15:
                SetProps(110, 12, 6, 1317, isSetExp);
                ADManager._instance.onEvent("level15");
                break;
            case 16:
                SetProps(110, 12, 6, 1417, isSetExp);
                break;
            case 17:
                SetProps(110, 12, 6, 1519, isSetExp);
                break;
            case 18:
                SetProps(110, 12, 6, 1656, isSetExp);
                break;
            case 19:
                SetProps(110, 15, 6, 2035, isSetExp);
                break;
            case 20:
                SetProps(110, 15, 6, 2139, isSetExp);
                ADManager._instance.onEvent("level20");              
                break;
            case 21:
                SetProps(180, 25, 15, 2403, isSetExp);
                break;
            case 22:
                SetProps(180, 25, 15, 2668, isSetExp);
                break;
            case 23:
                SetProps(180, 25, 15, 2806, isSetExp);
                break;
            case 24:
                SetProps(180, 25, 15, 2961, isSetExp);
                break;
            case 25:
                SetProps(180, 25, 15, 3151, isSetExp);
                ADManager._instance.onEvent("level25");
                break;
            case 26:
                SetProps(180, 25, 15, 3364, isSetExp);
                break;
            case 27:
                SetProps(180, 25, 15, 3553, isSetExp);
                break;
            case 28:
                SetProps(180, 25, 15, 3703, isSetExp);
                break;
            case 29:
                SetProps(180, 25, 15, 4018, isSetExp);
                break;
            case 30:
                SetProps(180, 25, 15, 4284, isSetExp);
                ADManager._instance.onEvent("level30");                
                break;
            case 31:
                SetProps(300, 50, 35, 4646, isSetExp);
                break;
            case 32:
                SetProps(300, 50, 35, 4959, isSetExp);
                break;
            case 33:
                SetProps(300, 50, 35, 5237, isSetExp);
                break;
            case 34:
                SetProps(300, 50, 35, 5589, isSetExp);
                break;
            case 35:
                SetProps(300, 50, 35, 5901, isSetExp);
                ADManager._instance.onEvent("level35");
                break;
            case 36:
                SetProps(300, 50, 35, 6215, isSetExp);
                break;
            case 37:
                SetProps(300, 50, 35, 6529, isSetExp);
                break;
            case 38:
                SetProps(300, 50, 35, 6843, isSetExp);
                break;
            case 39:
                SetProps(300, 50, 35, 7046, isSetExp);
                break;
            case 40:
                SetProps(300, 50, 35, 8556, isSetExp);
                ADManager._instance.onEvent("level40");                
                break;
            case 41:
                SetProps(500, 110, 60, 8970, isSetExp);
                break;
            case 42:
                SetProps(500, 110, 60, 9384, isSetExp);
                break;
            case 43:
                SetProps(500, 110, 60, 9800, isSetExp);
                break;
            case 44:
                SetProps(500, 110, 60, 10212, isSetExp);
                break;
            case 45:
                SetProps(500, 110, 60, 10626, isSetExp);
                ADManager._instance.onEvent("level45");
                break;
            case 46:
                SetProps(500, 110, 60, 11040, isSetExp);
                break;
            case 47:
                SetProps(500, 110, 60, 11868, isSetExp);
                break;
            case 48:
                SetProps(500, 110, 60, 13248, isSetExp);
                break;
            case 49:
                SetProps(500, 110, 60, 14432, isSetExp);
                break;
            case 50:
                SetProps(800, 250, 95, 15582, isSetExp);
                ADManager._instance.onEvent("level50");               
                break;
            case 51:
                SetProps(800, 250, 95, 16780, isSetExp);
                break;
            case 52:
                SetProps(800, 250, 95, 18270, isSetExp);
                break;
            case 53:
                SetProps(800, 250, 95, 19300, isSetExp);
                break;
            case 54:
                SetProps(800, 250, 95, 20690, isSetExp);
                break;
            case 55:
                SetProps(800, 250, 95, 21710, isSetExp);
                ADManager._instance.onEvent("level55");
                break;
            case 56:
                SetProps(800, 250, 95, 22965, isSetExp);
                break;
            case 57:
                SetProps(800, 250, 95, 23990, isSetExp);
                break;
            case 58:
                SetProps(800, 250, 95, 24750, isSetExp);
                break;
            case 59:
                SetProps(800, 250, 95, 25760, isSetExp);                
                break;
            case 60:
                SetProps(800, 250, 95, 27025, isSetExp);
                ADManager._instance.onEvent("level60");
                break;
            case 61:
                SetProps(800, 250, 95, 28290, isSetExp);
                break;
            case 62:
                SetProps(800, 250, 95, 28900, isSetExp);
                break;
            case 63:
                SetProps(800, 250, 95, 29400, isSetExp);
                break;
            case 64:
                SetProps(800, 250, 95, 30200, isSetExp);
                break;
            case 65:
                SetProps(800, 250, 95, 31700, isSetExp);
                break;
            case 66:
                SetProps(800, 250, 95, 33500, isSetExp);
                break;
            case 67:
                SetProps(800, 250, 95, 35400, isSetExp);
                break;
            case 68:
                SetProps(800, 250, 95, 37400, isSetExp);
                break;
            case 69:
                SetProps(800, 250, 95, 39100, isSetExp);
                break;
            case 70:
                SetProps(800, 250, 95, 41300, isSetExp);
                break;
            case 71:
                SetProps(800, 250, 95, 43600, isSetExp);
                break;
            case 72:
                SetProps(800, 250, 95, 46000, isSetExp);
                break;
            case 73:
                SetProps(800, 250, 95, 48500, isSetExp);
                break;
            case 74:
                SetProps(800, 250, 95, 51100, isSetExp);
                break;
            case 75:
                SetProps(800, 250, 95, 53800, isSetExp);
                break;
            case 76:
                SetProps(800, 250, 95, 56600, isSetExp);
                break;
            case 77:
                SetProps(800, 250, 95, 59500, isSetExp);
                break;
            case 78:
                SetProps(800, 250, 95, 62500, isSetExp);
                break;
            case 79:
                SetProps(800, 250, 95, 65600, isSetExp);
                break;
            case 80:
                SetProps(800, 250, 95, 68800, isSetExp);
                break;
            case 81:
                SetProps(800, 250, 95, 72100, isSetExp);
                break;
            case 82:
                SetProps(800, 250, 95, 75500, isSetExp);
                break;
            case 83:
                SetProps(800, 250, 95, 79000, isSetExp);
                break;
            case 84:
                SetProps(800, 250, 95, 82600, isSetExp);
                break;
            case 85:
                SetProps(800, 250, 95, 86400, isSetExp);
                break;
            case 86:
                SetProps(800, 250, 95, 90300, isSetExp);
                break;
            case 87:
                SetProps(800, 250, 95, 94000, isSetExp);
                break;
            case 88:
                SetProps(800, 250, 95, 98100, isSetExp);
                break;
            case 89:
                SetProps(800, 250, 95, 102300, isSetExp);
                break;
            case 90:
                SetProps(800, 250, 95, 106600, isSetExp);
                break;
            case 91:
                SetProps(800, 250, 95, 111000, isSetExp);
                break;
            case 92:
                SetProps(800, 250, 95, 115500, isSetExp);
                break;
            case 93:
                SetProps(800, 250, 95, 120100, isSetExp);
                break;
            case 94:
                SetProps(800, 250, 95, 124800, isSetExp);
                break;
            case 95:
                SetProps(800, 250, 95, 129700, isSetExp);
                break;
            case 96:
                SetProps(800, 250, 95, 134700, isSetExp);
                break;
            case 97:
                SetProps(800, 250, 95, 139800, isSetExp);
                break;
            case 98:
                SetProps(800, 250, 95, 145000, isSetExp);
                break;
            case 99:
                SetProps(800, 250, 95, 150300, isSetExp);
                break;           
        }      
    }

    void SetProps(int _hp, int _atk, int _def, int _maxExp, bool isSetExp = false)
    {
        if (isSetExp == false)
        {
            maxHp += _hp;
            hp = maxHp;         
            atkValue += _atk;
            def += _def;          
        }
        maxExp = _maxExp;        
    }
    public void LvTaskCheck(int lv)//µÈ¼¶ÈÎÎñ¼ì²â
    {
        if (lv >= 10 && lv < 20)
            TaskSystem.Instance.CheckTask(1002, 1);
        if (lv >= 20 && lv < 30)
            TaskSystem.Instance.CheckTask(1006, 5);
        if (lv >= 30 && lv < 40)
            TaskSystem.Instance.CheckTask(1009, 8);
        if (lv >= 40 && lv < 50)
            TaskSystem.Instance.CheckTask(1012, 11);
        if (lv >= 50 && lv < 60)
            TaskSystem.Instance.CheckTask(1015, 14);
        if (lv >= 60)
            TaskSystem.Instance.CheckTask(1018, 19);
    }
}