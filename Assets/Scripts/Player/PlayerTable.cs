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

    public void InitPlayerData(StateType _stateType)
    {       
        switch (_stateType)
        {
            case StateType.”◊ ﬁ:
                InitData(Y_Pool);
                break;
            case StateType.√Õ ﬁ:               
                InitData(M_Pool);
                break;
            case StateType.ªƒ ﬁ:                
                InitData(H_Pool);
                break;
            case StateType.ª√ ﬁ:               
                InitData(A_Pool);
                break;
            case StateType.…Ò ﬁ:              
                InitData(S_Pool);
                break;           
        }                
    }

    List<int> rateList = new List<int>();
    void InitData(MonsterPool tmpPool)
    {
        rateList.Clear();
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0)//¥¥Ω®Ω«…´«∞≥ı ºªØÕÊº“ ˝æ›
        {
            lv = 1;
            hpReceiveRate = 0;
            exp = 0;
            maxExp = 80;
            hp = 0;
            atkValue = 0;
            def = 0;          
            runSpeed = 0;          
        }       
        for (int i = 0; i < tmpPool.Monsters.Length; i++)
        {
            rateList.Add(tmpPool.Monsters[i].rate);
        }
        if (tmpPool== Y_Pool)
        {
            if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
            {
                monsterId = tmpPool.Monsters[rand(rateList.ToArray(), 100)].monsterId;
                PlayerPrefs.SetInt("monsterId", (int)monsterId);
            }
            else
            {
                if (PlayerPrefs.GetInt("monsterId") == 0)
                    monsterId = MonsterId.◊¶Õ‹;
                else
                    monsterId = MonsterId.œ…—Ú;
                PlayerPrefs.SetInt("monsterId", (int)monsterId);
            }
        }
        else
            monsterId = tmpPool.Monsters[rand(rateList.ToArray(), 100)].monsterId;
        hpReceiveRate += tmpPool.hpReceiveRate;
        hp += tmpPool.hp;
        maxHp = hp;
        atkValue += tmpPool.atkValue;
        def += tmpPool.def;      
        runSpeed = tmpPool.runSpeed;
        originalScale = GetMonsterData(stateType, monsterId).originalScale;
        cameraHight = GetMonsterData(stateType, monsterId).cameraHight;
        cameraDis = GetMonsterData(stateType, monsterId).cameraDis;
    }

    void CheckSeamMonster(MonsterPool monsterPool)
    {
        if (PlayerPrefs.GetInt("monsterId") == (int)monsterId)
        {
            monsterId = monsterPool.Monsters[rand(rateList.ToArray(), 100)].monsterId;
            CheckSeamMonster(monsterPool);
        }
        else
        {
            PlayerPrefs.SetInt("monsterId", (int)monsterId);
        }
    }
      

    public MonsterData GetMonsterData(StateType stateType, MonsterId monsterId)
    {
        MonsterData tmpData=null;
        switch (stateType)
        {
            case StateType.”◊ ﬁ:
                for (int i = 0; i < Y_Pool.Monsters.Length; i++)
                {
                    if (monsterId == Y_Pool.Monsters[i].monsterId)
                        tmpData = Y_Pool.Monsters[i];
                }
                break;
            case StateType.√Õ ﬁ:
                for (int i = 0; i < M_Pool.Monsters.Length; i++)
                {
                    if (monsterId == M_Pool.Monsters[i].monsterId)
                        tmpData = M_Pool.Monsters[i];
                }
                break;
            case StateType.ªƒ ﬁ:
                for (int i = 0; i < H_Pool.Monsters.Length; i++)
                {
                    if (monsterId == H_Pool.Monsters[i].monsterId)
                        tmpData = H_Pool.Monsters[i];
                }
                break;
            case StateType.ª√ ﬁ:
                for (int i = 0; i < A_Pool.Monsters.Length; i++)
                {
                    if (monsterId == A_Pool.Monsters[i].monsterId)
                        tmpData = A_Pool.Monsters[i];
                }
                break;
            case StateType.…Ò ﬁ:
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
        else
            return false;       
    }

    public void SetExp(int lv)
    {
        if (lv > 50)
        {
            ADManager._instance.onEvent("level50");
            SetProps(100, 10f, 100, 50, 8000);
            return;
        }
        switch (lv)
        {
            case 2:
                SetProps(100);
                 ADManager._instance.onEvent("level2");
                break;
            case 3:
                SetProps(130);
                break;
            case 4:
                SetProps(152);
                break;
            case 5:
                SetProps(178);
                 ADManager._instance.onEvent("level5");
                break;
            case 6:
                SetProps(205);
                break;
            case 7:
                SetProps(235);
                break;
            case 8:
                SetProps(255);
                break;
            case 9:
                SetProps(320);
                break;
            case 10:
                SetProps(550);
                 ADManager._instance.onEvent("level10");
                break;
            case 11:
                SetProps(640);
                break;
            case 12:
                SetProps(730);
                break;
            case 13:
                SetProps(810);
                break;
            case 14:
                SetProps(890);
                break;
            case 15:
                SetProps(970);
                 ADManager._instance.onEvent("level15");
                break;
            case 16:
                SetProps(1060);
                break;
            case 17:
                SetProps(1130);
                break;
            case 18:
                SetProps(1210);
                break;
            case 19:
                SetProps(1320);
                break;
            case 20:
                SetProps(1560);
                 ADManager._instance.onEvent("level20");
                break;
            case 21:
                SetProps(1710);
                break;
            case 22:
                SetProps(1920);
                break;
            case 23:
                SetProps(2130);
                break;
            case 24:
                SetProps(2240);
                break;
            case 25:
                SetProps(2360);
                 ADManager._instance.onEvent("level25");
                break;
            case 26:
                SetProps(2510);
                break;
            case 27:
                SetProps(2680);
                break;
            case 28:
                SetProps(2830);
                break;
            case 29:
                SetProps(2950);
                break;
            case 30:
                SetProps(3200);
                 ADManager._instance.onEvent("level30");
                break;
            case 31:
                SetProps(3450);
                break;
            case 32:
                SetProps(3700);
                break;
            case 33:
                SetProps(3950);
                break;
            case 34:
                SetProps(4200);
                break;
            case 35:
                SetProps(4450);
                 ADManager._instance.onEvent("level35");
                break;
            case 36:
                SetProps(4700);
                break;
            case 37:
                SetProps(4950);
                break;
            case 38:
                SetProps(5200);
                break;
            case 39:
                SetProps(5450);
                break;
            case 40:
                SetProps(5900);
                 ADManager._instance.onEvent("level40");
                break;
            case 41:
                SetProps(6200);
                break;
            case 42:
                SetProps(6500);
                break;
            case 43:
                SetProps(6800);
                break;
            case 44:
                SetProps(7100);
                break;
            case 45:
                SetProps(7400);
                 ADManager._instance.onEvent("level45");
                break;
            case 46:
                SetProps(7700);
                break;
            case 47:
                SetProps(8000);
                break;
            case 48:
                SetProps(8300);
                break;
            case 49:
                SetProps(8600);
                break;
        }
        SceneCtrl.Instance.LvEvent(lv);
    }
    public void LvUp(int lv)
    {
        if (lv > 50)
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            ADManager._instance.onEvent("level50");
            SetProps(100, 10f, 100, 50, 8000);
            return;
        }          
        switch (lv)
        {
            case 2:
                SetProps(50, 6.25f, 7, 2, 100);
                 ADManager._instance.onEvent("level2");
                break;
            case 3:
                SetProps(60, 7.5f, 8, 3, 130);
                break;
            case 4:
                SetProps(80, 10f, 10, 3, 152);
                break;
            case 5:
                SetProps(80, 10, 8, 1, 178);
                 ADManager._instance.onEvent("level5");
                break;
            case 6:
                SetProps(80, 10, 7, 6, 205);
                break;
            case 7:
                SetProps(90, 11.25f, 9, 3, 235);
                break;
            case 8:
                SetProps(80, 10, 8, 5, 255);
                break;
            case 9:
                SetProps(100, 12.5f, 10, 5, 320);
                break;
            case 10:
                SetProps(220, 27.5f, 28, 7, 550);
                 ADManager._instance.onEvent("level10");
                break;
            case 11:
                SetProps(260, 32.5f, 22, 7, 640);
                break;
            case 12:
                SetProps(250, 31.25f, 27, 8, 730);
                break;
            case 13:
                SetProps(240, 30f, 25, 7, 810);
                break;
            case 14:
                SetProps(210, 26.25f, 24, 9, 890);
                break;
            case 15:
                SetProps(250, 31.25f, 22, 6, 970);
                 ADManager._instance.onEvent("level15");
                break;
            case 16:
                SetProps(250, 31.25f, 22, 8, 1060);
                break;
            case 17:
                SetProps(250, 31.25f, 22, 8, 1130);
                break;
            case 18:
                SetProps(230, 28.75f, 20, 6, 1210);
                break;
            case 19:
                SetProps(250, 31.25f, 19, 9, 1320);
                break;
            case 20:
                SetProps(420, 52.5f, 48, 18, 1560);
                 ADManager._instance.onEvent("level20");
                break;
            case 21:
                SetProps(480, 60, 47, 18, 1710);
                break;
            case 22:
                SetProps(540, 67.5f, 54, 19, 1920);
                break;
            case 23:
                SetProps(460, 57.5f, 52, 14, 2130);
                break;
            case 24:
                SetProps(530, 66.25f, 49, 16, 2240);
                break;
            case 25:
                SetProps(480, 60, 49, 18, 2360);
                 ADManager._instance.onEvent("level25");
                break;
            case 26:
                SetProps(470, 58.75f, 48, 17, 2510);
                break;
            case 27:
                SetProps(490, 61.25f, 52, 18, 2680);
                break;
            case 28:
                SetProps(470, 58.75f, 47, 17, 2830);
                break;
            case 29:
                SetProps(530, 66.25f, 53, 20, 2950);
                break;
            case 30:
                SetProps(1020, 127.5f, 130, 35, 3200);
                 ADManager._instance.onEvent("level30");
                break;
            case 31:
                SetProps(1070, 133.5f, 122, 41, 3450);
                break;
            case 32:
                SetProps(1060, 132.5f, 121, 47, 3700);
                break;
            case 33:
                SetProps(1040, 130f, 122, 48, 3950);
                break;
            case 34:
                SetProps(1080, 135, 133, 47, 4200);
                break;
            case 35:
                SetProps(1140, 142.5f, 144, 44, 4450);
                 ADManager._instance.onEvent("level35");
                break;
            case 36:
                SetProps(1130, 141.25f, 163, 49, 4700);
                break;
            case 37:
                SetProps(1160, 145, 127, 50, 4950);
                break;
            case 38:
                SetProps(1170, 146.25f, 126, 49, 5200);
                break;
            case 39:
                SetProps(1370, 171.25f, 151, 45, 5450);
                break;
            case 40:
                SetProps(2410, 301.25f, 291, 127, 5900);
                 ADManager._instance.onEvent("level40");
                break;
            case 41:
                SetProps(2370, 296.25f, 340, 128, 6200);
                break;
            case 42:
                SetProps(2350, 293.25f, 270, 130, 6500);
                break;
            case 43:
                SetProps(2340, 292.5f, 282, 130, 6800);
                break;
            case 44:
                SetProps(2310, 288.75f, 274, 120, 7100);
                break;
            case 45:
                SetProps(2420, 302.5f, 280, 123, 7400);
                 ADManager._instance.onEvent("level45");
                break;
            case 46:
                SetProps(2555, 319.25f, 286, 132, 7700);
                break;
            case 47:
                SetProps(2645, 330.25f, 284, 125, 8000);
                break;
            case 48:
                SetProps(2490, 311.25f, 258, 150, 8300);
                break;
            case 49:
                SetProps(2660, 333.5f, 256, 240, 8600);
                break;
        }
        //SceneCtrl.Instance.LvEvent(lv);
    }

    void SetProps(float _hp, float _hpReceiveRate, float _atk, float _def, float _maxExp)
    {       
        maxHp += _hp;
        hp = maxHp;
        hpReceiveRate += _hpReceiveRate;
        atkValue += _atk;
        def += _def;
        maxExp = _maxExp;
    }
    void SetProps(float _maxExp)
    {       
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
    public MonsterId monsterId;//¿‡–Õ
    public string name;   //√˚◊÷   
    public string describe;//√Ë ˆ
    public int rate;//∑ıªØ∏≈¬ 
    public Vector3 originalScale;
    public float atkRadius;
    public float cameraHight;   
    public float cameraDis;
    [ShowAssetPreview(64, 64)]
    public Sprite headPortrait;
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//ƒ£–Õ
}

[Serializable]
public class MonsterPool
{
    [Header("ª˘¥° Ù–‘")]
    public StateType stateType;//Ω◊∂Œ   
    public float hp;//≥ı º—™¡ø
    public float hpReceiveRate;//ª÷∏¥ÀŸ∂»
    public float atkValue;//π•ª˜¡¶
    public float def;//∑¿”˘   
    public float runSpeed;//±º≈‹ÀŸ∂»   
    public MonsterData[] Monsters;   
}