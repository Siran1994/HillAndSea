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

    public PlayerInfo[] playerInfos;
    public PlayerInfo GetPlayerInfo(PlayerType playerType)
    {

        switch (playerType)
        {
            case PlayerType.ÏÉÑò:
                return playerInfos[0];
            case PlayerType.÷è÷ë:
                return playerInfos[1];
            case PlayerType.µØÁú:
                return playerInfos[2];
            case PlayerType.Ñ¸ÃÍÁú:
                return playerInfos[3];
        }
        return playerInfos[0];
    }   

    public StateType stateType;//½×¶Î;
    public MonsterId monsterId;
    public int lv;
    public string monsterName;    
    public string describe;   
    public float hpReceiveRate;
    public float hp;
    public float maxHp;
    public float exp;
    public float maxExp;
    public float def;
    public float atkValue;
    public float walkSpeed;
    public float runSpeed;
    public float scaleRate;
    [ShowAssetPreview()]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;

    [Header("Ó×ÊÞ³Ø")]
    public MonsterPool Y_Pool;
    [Header("ÃÍÊÞ³Ø")]
    public MonsterPool M_Pool;
    [Header("»ÄÊÞ³Ø")]
    public MonsterPool H_Pool;
    [Header("»ÃÊÞ³Ø")]
    public MonsterPool A_Pool;
    [Header("ÉñÊÞ³Ø")]
    public MonsterPool S_Pool;

    public void InitPlayerData(StateType stateType)
    {
        MonsterPool tmpPool = null;
        switch (stateType)
        {
            case StateType.Ó×ÊÞ:
                tmpPool = Y_Pool;
                break;
            case StateType.ÃÍÊÞ:
                tmpPool = M_Pool;
                break;
            case StateType.»ÄÊÞ:
                tmpPool = H_Pool;
                break;
            case StateType.»ÃÊÞ:
                tmpPool = A_Pool;
                break;
            case StateType.ÉñÊÞ:
                tmpPool = S_Pool;
                break;           
        }      
        monsterId = tmpPool.GetMonster().monsterId;
        lv = 1;
        monsterName = tmpPool.GetMonster().name;
        describe = tmpPool.GetMonster().describe;
        hpReceiveRate= tmpPool.hpReceiveRate;
        hp = tmpPool.hp;
        maxHp = hp;
        exp = 0;
        maxExp = exp;
        def = tmpPool.def;
        atkValue= tmpPool.atkValue;
        walkSpeed = tmpPool.walkSpeed;
        runSpeed = tmpPool.runSpeed;
        scaleRate = 1;
        prefab = tmpPool.GetMonster().prefab;
        headPortrait = tmpPool.headPortrait;
    }
}




[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//ÀàÐÍ
    public string name;   //Ãû×Ö   
    public string describe;//ÃèÊö
    public int rate;//·õ»¯¸ÅÂÊ
    [ShowAssetPreview(32, 32)]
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

[Serializable]
public class PlayerInfo
{
    public PlayerType playerType;
    public string name;
    public string classInfo;
    public string describe;
    public int lv;
    public int hpReceiveRate;
    public float hp;
    public float maxHp;
    public float exp;
    public float maxExp;
    public float def;
    public float atkValue;
    public float walkSpeed;
    public float runSpeed;
    public float scaleRate;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;
}
