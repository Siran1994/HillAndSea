using NaughtyAttributes;
using System;
using UnityEditor.Animations;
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

    public GameObject GetPlayerPrefab(PlayerType playerType)
    {
        GameObject tmpObj = null;
        switch (playerType)
        {
            case PlayerType.—∏√Õ¡˙:
                tmpObj = playerInfos[0].prefab;
                break;
            case PlayerType.–°∫Ï:
                tmpObj = playerInfos[1].prefab;
                break;
        }
        return tmpObj;
    }

    public PlayerInfo GetPlayerInfo(PlayerType playerType)
    {
        switch (playerType)
        {
            case PlayerType.—∏√Õ¡˙:
                return playerInfos[0];
        }        
        return playerInfos[0];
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
    public int exp;
    public float maxHp;
    public float hp;
    public float def;
    public float atkValue;
    public float walkSpeed;
    public float runSpeed;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;

    

}
