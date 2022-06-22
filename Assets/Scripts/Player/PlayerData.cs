using NaughtyAttributes;
using System;
using UnityEditor.Animations;
using UnityEngine;
[CreateAssetMenu(menuName = "Create PlayerData", fileName = "PlayerData")]
[Serializable]
public class PlayerData : ScriptableObject
{
    private static PlayerData instance;
    public static PlayerData Instance
    {
        get
        {
            if (instance == null)
            {
                PlayerData PlayerData = (PlayerData)Resources.Load("PlayerData");
                instance = PlayerData;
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
            case PlayerType.Ð¡ºì:
                tmpObj = playerInfos[0].prefab;
                break;
        }
        return tmpObj;
    }

    public PlayerInfo GetPlayerInfo(PlayerType playerType)
    {
        switch (playerType)
        {
            case PlayerType.Ð¡ºì:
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
    public int lv;
    public int exp;
    public int maxHp;
    public int hp;
    public int def;
    public int atkValue;
    public float walkSpeed;
    public int runSpeed;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;

    

}
