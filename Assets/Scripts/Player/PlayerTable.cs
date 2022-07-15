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
    public float scaleRate;
    public float AtkRadius;
    public Vector3 originalScale;
    public float cameraHight;
    public float cameraDis;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;

    [Header("幼兽池")]
    public MonsterPool Y_Pool;
    [Header("猛兽池")]
    public MonsterPool M_Pool;
    [Header("荒兽池")]
    public MonsterPool H_Pool;
    [Header("幻兽池")]
    public MonsterPool A_Pool;
    [Header("神兽池")]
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
            scaleRate = 1;
            AtkRadius = 2f;

            classInfo = tmpPool.classInfo;
            monsterId = tmpPool.GetMonster().monsterId;
            monsterName = tmpPool.GetMonster().name;
            describe = tmpPool.GetMonster().describe;
            hpReceiveRate += tmpPool.hpReceiveRate;
            hp += tmpPool.hp;
            maxHp = hp;
            atkValue += tmpPool.atkValue;
            def += tmpPool.def;
            walkSpeed = tmpPool.walkSpeed;
            runSpeed = tmpPool.runSpeed;
            originalScale = tmpPool.GetMonster().originalScale;
            cameraHight= tmpPool.GetMonster().cameraHight;
            cameraDis = tmpPool.GetMonster().cameraDis;
            prefab = tmpPool.GetMonster().prefab;
            headPortrait = tmpPool.headPortrait;
        }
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
                SetProps(60, 7.5f, 8, 3, 140);
                break;
            case 4:
                SetProps(80, 10f, 10, 3, 190);
                break;
            case 5:
                SetProps(80, 10, 8, 1, 240);
                break;
            case 6:
                SetProps(80, 10, 7, 6, 295);
                break;
            case 7:
                SetProps(90, 11.25f, 9, 3, 370);
                break;
            case 8:
                SetProps(80, 10, 8, 5, 600);
                break;
            case 9:
                SetProps(100, 12.5f, 10, 5, 860);
                break;
            case 10:
                SetProps(220, 27.5f, 28, 7, 1200);
                break;
            case 11:
                SetProps(260, 32.5f, 22, 7, 1730);
                break;
            case 12:
                SetProps(250, 31.25f, 27, 8, 2310);
                break;
            case 13:
                SetProps(240, 30f, 25, 7, 2960);
                break;
            case 14:
                SetProps(210, 26.25f, 24, 9, 3770);
                break;
            case 15:
                SetProps(250, 31.25f, 22, 6, 4960);
                break;
            case 16:
                SetProps(250, 31.25f, 22, 8, 6120);
                break;
            case 17:
                SetProps(250, 31.25f, 22, 8, 7510);
                break;
            case 18:
                SetProps(230, 28.75f, 20, 6, 8230);
                break;
            case 19:
                SetProps(250, 31.25f, 19, 9, 10320);
                break;
            case 20:
                SetProps(420, 52.5f, 48, 18, 14560);
                break;
            case 21:
                SetProps(480, 60, 47, 18, 18230);
                break;
            case 22:
                SetProps(540, 67.5f, 54, 19, 22130);
                break;
            case 23:
                SetProps(460, 57.5f, 52, 14, 28410);
                break;
            case 24:
                SetProps(530, 66.25f, 49, 16, 35620);
                break;
            case 25:
                SetProps(480, 60, 49, 18, 44600);
                break;
            case 26:
                SetProps(470, 58.75f, 48, 17, 54900);
                break;
            case 27:
                SetProps(490, 61.25f, 52, 18, 67200);
                break;
            case 28:
                SetProps(470, 58.75f, 47, 17, 71210);
                break;
            case 29:
                SetProps(530, 66.25f, 53, 20, 102000);
                break;
            case 30:
                SetProps(1020, 127.5f, 130, 35, 124500);
                break;
            case 31:
                SetProps(1070, 133.5f, 122, 41, 152000);
                break;
            case 32:
                SetProps(1060, 132.5f, 121, 47, 186000);
                break;
            case 33:
                SetProps(240, 30f, 25, 7, 236320);
                break;
            case 34:
                SetProps(210, 26.25f, 24, 9, 286400);
                break;
            case 35:
                SetProps(250, 31.25f, 22, 6, 356120);
                break;
            case 36:
                SetProps(250, 31.25f, 22, 8, 431200);
                break;
            case 37:
                SetProps(250, 31.25f, 22, 8, 510200);
                break;
            case 38:
                SetProps(230, 28.75f, 20, 6, 604500);
                break;
            case 39:
                SetProps(250, 31.25f, 19, 9, 941230);
                break;
            case 40:
                SetProps(420, 52.5f, 48, 18, 1110000);
                break;

        }
    }

    void SetProps(float _hp, float _hpReceiveRate, float _atk, float _def, float _maxExp)
    {
        exp = 0;
        hp += _hp;
        maxHp = hp;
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

    [ShowAssetPreview(32,32)]
    public Sprite headPortrait;
    public MonsterData[] Monsters;

    public MonsterData GetMonster()
    {       
        int rate = UnityEngine.Random.Range(0, 100);

        for (int i = 0; i < Monsters.Length; i++)
        {
            if (Monsters[i].rate >= rate)
            {
                return Monsters[i];
            }
        }
        return null;
    }
}