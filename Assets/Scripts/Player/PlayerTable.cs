using System;
using System.IO;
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
    [Header("幼兽池")]
    [SerializeField]
    public MonsterPool Y_Pool;
    [Header("猛兽池")]
    [SerializeField]
    public MonsterPool M_Pool;
    [Header("荒兽池")]
    [SerializeField]
    public MonsterPool H_Pool;
    [Header("幻兽池")]
    [SerializeField]
    public MonsterPool A_Pool;
    [Header("神兽池")]
    [SerializeField]
    public MonsterPool S_Pool;
    [Header("真灵池")]
    [SerializeField]
    public MonsterPool Z_Pool;
    [Header("成长属性表")]
    [SerializeField]
    public LvUpDataTable lvUpDataTable;
    #region 持久数据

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
    #endregion
    #region 临时数据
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
        set { skillCd = value; }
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
    #endregion    
    public void InitPlayerData(StateType _stateType, int index)
    {
        switch (_stateType)
        {
            case StateType.幼兽:
                InitData(Y_Pool, index);
                break;
            case StateType.猛兽:
                InitData(M_Pool, index);
                break;
            case StateType.荒兽:
                InitData(H_Pool, index);
                break;
            case StateType.幻兽:
                InitData(A_Pool, index);
                break;
            case StateType.神兽:
                InitData(S_Pool, index);
                break;
            case StateType.真灵:
                InitData(Z_Pool, index);
                break;
        }
    }  
    void InitData(MonsterPool tmpPool,int index)
    {       
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//创建角色前初始化玩家数据
        {
#if UNITY_EDITOR
            lv = 60;
            exp = 0;
            maxExp = 80;
            maxHp = 0;
            hp = 0;
            atkValue = 0;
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
        // hp += monsterData.hp;
        // maxHp += monsterData.hp;
        // atkValue += monsterData.atkValue;
        //def += monsterData.def;
        SetData(lv);//设置属性
        runSpeed = tmpPool.runSpeed;
        originalScale = monsterData.originalScale;
        gdModeScale = monsterData.gdModeScale;
        cameraHight = monsterData.cameraHight;
        cameraDis = monsterData.cameraDis;
        cameraOffset = monsterData.cameraOffset;       
        PlayerPrefs.SetInt(tmpPool.Monsters[index].name + "UnLocked", 1);        
    }   
    public MonsterData GetMonsterData(StateType stateType, MonsterId monsterId)
    {
        MonsterData tmpData = null;       
        switch (stateType)
        {
            case StateType.幼兽:
                for (int i = 0; i < Y_Pool.Monsters.Length; i++)
                {
                    if (monsterId == Y_Pool.Monsters[i].monsterId)
                        tmpData = Y_Pool.Monsters[i];
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.爪蛙;
                    tmpData = Y_Pool.Monsters[0];
                    originalScale = 4;
                }                    
                break;
            case StateType.猛兽:
                for (int i = 0; i < M_Pool.Monsters.Length; i++)
                {
                    if (monsterId == M_Pool.Monsters[i].monsterId)
                        tmpData = M_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.鸡蛇兽;
                    tmpData = M_Pool.Monsters[0];
                    originalScale = 1;
                }                    
                break;
            case StateType.荒兽:
                for (int i = 0; i < H_Pool.Monsters.Length; i++)
                {
                    if (monsterId == H_Pool.Monsters[i].monsterId)
                        tmpData = H_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.翼虎;
                    tmpData = H_Pool.Monsters[0];
                    originalScale = 1.3f;
                }                    
                break;
            case StateType.幻兽:
                for (int i = 0; i < A_Pool.Monsters.Length; i++)
                {
                    if (monsterId == A_Pool.Monsters[i].monsterId)
                        tmpData = A_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.螃蟹;
                    tmpData = A_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.神兽:
                for (int i = 0; i < S_Pool.Monsters.Length; i++)
                {
                    if (monsterId == S_Pool.Monsters[i].monsterId)
                        tmpData = S_Pool.Monsters[i];                   
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.鳍牛;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
            case StateType.真灵:
                for (int i = 0; i < Z_Pool.Monsters.Length; i++)
                {                                
                    if (monsterId == Z_Pool.Monsters[i].monsterId)
                        tmpData = Z_Pool.Monsters[i];                    
                }
                if (tmpData == null)
                {
                    monsterId = MonsterId.混沌;
                    tmpData = S_Pool.Monsters[0];
                    originalScale = 1.5f;
                }                    
                break;
        }       
        return tmpData;
    }
  
    public bool IsCanBig(int lv)//进阶条件检测
    {
        if (lv % 10 == 0 && stateType < StateType.真灵 && lv < 60)
            return true;
        else
            return false;
    }
    public void LvUp(int lv, bool isSetExp = false)
    {
        SceneCtrl.Instance.LvEvent(lv);      
        if (lv > 99)
        {           
            if (isSetExp == false)
            {
                maxHp = 35000;
                hp = maxHp;
                atkValue = 4900;
                def += 3700;
            }
            maxExp = 150000 + 5000 * (lv - 99);
            return;
        }
        SetData(lv, isSetExp);//设置属性
        switch (lv)//等级打点
        {
            case 2:case 5:case 10: case 15:case 20: case 25:case 30: case 35: case 40:case 45: case 50:case 55: case 60:
                ADManager._instance.onEvent("level" + lv);
                break;           
        }
    }
    void SetData(int lv, bool isSetExp = false)
    {
        var Data = GetLvDataByMonsterId(lv);

        if (isSetExp == false)
        {
            maxHp = Data.hp;
            hp = maxHp;
            atkValue = Data.atk;
            def = Data.def;
        }
        maxExp = Data.exp;
    }

    public Data GetLvDataByMonsterId(int lv, MonsterId monsterId = MonsterId.爪蛙)
    {
        Data data;
        TextAsset ExpText = lvUpDataTable.ExpTable;//经验值表
        TextAsset textAsset = lvUpDataTable.GetData(monsterId).Lvdata;//怪物属性表
        string[] lines1= ExpText.text.Split('\n');
        string[] lines2 = textAsset.text.Split('\n');     
        var datas = lines2[lv - 1].Split(',');
        data.hp = int.Parse(datas[0]);      
        data.atk = int.Parse(datas[1]);       
        data.def = int.Parse(datas[2]);
        data.exp = int.Parse(lines1[lv - 1]);
        Debug.Log(lines1[lv - 1]);
        return data;
    }
    public struct Data
    {
        public int hp;
        public int atk;
        public int def;
        public int exp;
    }
}