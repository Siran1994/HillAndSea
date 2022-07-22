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
                PlayerTable PlayerTable = (PlayerTable)Resources.Load("PlayerData/PlayerTable");
                instance = PlayerTable;                
            }
            return instance;
        }
    }

    public StateType stateType;//阶段;
    public MonsterId monsterId;
    public string classInfo;
    public string monsterName;
    public string describe;
    public int lv;
    public float hpReceiveRate;
    public float exp;
    public float maxExp;
    public float hp;
    public float maxHp;
    public float atkValue;
    public float def;
    public float walkSpeed;
    public float runSpeed;  
    public float AtkRadius;
    public Vector3 originalScale;
    public float cameraHight;
    public float cameraDis;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;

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

    public void InitPlayerData(StateType _stateType)
    {
        MonsterPool tmpPool = null;
        switch (_stateType)
        {
            case StateType.幼兽:
                tmpPool = Y_Pool;
                break;
            case StateType.猛兽:
                tmpPool = M_Pool;
                break;
            case StateType.荒兽:
                tmpPool = H_Pool;
                break;
            case StateType.幻兽:
                tmpPool = A_Pool;
                break;
            case StateType.神兽:
                tmpPool = S_Pool;
                break;           
        }
        stateType = _stateType;
        if (PlayerPrefs.GetInt("isHaveRole", 0) == 0 || prefab == null)//创建角色前初始化玩家数据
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
            AtkRadius = 1.5f;           

            classInfo = tmpPool.classInfo;
            monsterId = tmpPool.CurrentMonsterData.monsterId;
            monsterName = tmpPool.CurrentMonsterData.name;
            describe = tmpPool.CurrentMonsterData.describe;
            hpReceiveRate += tmpPool.hpReceiveRate;
            hp += tmpPool.hp;
            maxHp = hp;
            atkValue += tmpPool.atkValue;
            def += tmpPool.def;
            walkSpeed = tmpPool.walkSpeed;
            runSpeed = tmpPool.runSpeed;
            originalScale = tmpPool.CurrentMonsterData.originalScale;
            cameraHight = tmpPool.CurrentMonsterData.cameraHight;
            cameraDis = tmpPool.CurrentMonsterData.cameraDis;
            prefab = tmpPool.CurrentMonsterData.prefab;
            headPortrait = tmpPool.CurrentMonsterData.headPortrait;
        }
        else
        {
            classInfo = tmpPool.classInfo;
            monsterId = tmpPool.CurrentMonsterData.monsterId;
            monsterName = tmpPool.CurrentMonsterData.name;
            describe = tmpPool.CurrentMonsterData.describe;
            hpReceiveRate += tmpPool.hpReceiveRate;
            hp += tmpPool.hp;
            maxHp = hp;
            atkValue += tmpPool.atkValue;
            def += tmpPool.def;
            walkSpeed = tmpPool.walkSpeed;
            runSpeed = tmpPool.runSpeed;
            originalScale = tmpPool.CurrentMonsterData.originalScale;
            cameraHight = tmpPool.CurrentMonsterData.cameraHight;
            cameraDis = tmpPool.CurrentMonsterData.cameraDis;
            prefab = tmpPool.CurrentMonsterData.prefab;
            headPortrait = tmpPool.CurrentMonsterData.headPortrait;
        }

       // EditorUtility.SetDirty(instance);
        //AssetDatabase.SaveAssets();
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
}

[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//类型
    public string name;   //名字   
    public string describe;//描述
    public int rate;//孵化概率
    public Vector3 originalScale;
    public float cameraHight;
    public float cameraDis;
    [ShowAssetPreview(64, 64)]
    public Sprite headPortrait;
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//模型
}

[Serializable]
public class MonsterPool
{
    [Header("基础属性")]
    public StateType stateType;//阶段
    public string classInfo;
    public float hp;//初始血量
    public float hpReceiveRate;//恢复速度
    public float atkValue;//攻击力
    public float def;//防御
    public float walkSpeed;//移动速度
    public float runSpeed;//奔跑速度   
    public MonsterData[] Monsters;

    MonsterData currentMonsterData = null;
    int MonsterIndex = -1;
    List<int> rateList = new List<int>();  
    public MonsterData CurrentMonsterData
    {
        get
        {
            for (int i = 0; i < Monsters.Length; i++)
                rateList.Add(Monsters[i].rate);
            TimeManager.DelayCallBack(1f, delegate
            {
                rateList = null;
                MonsterIndex = -1;               
            });
            if (MonsterIndex == -1)
                MonsterIndex = rand(rateList.ToArray(), 100);
            currentMonsterData = Monsters[MonsterIndex];
            return currentMonsterData;
        }
    }
    public int rand(int[] rate, int total)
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
    //rate:几率数组（%），  total：几率总和（100%）
    // Debug.Log(rand(new int[] { 10, 5, 15, 20, 30, 5, 5,10 }, 100));
}