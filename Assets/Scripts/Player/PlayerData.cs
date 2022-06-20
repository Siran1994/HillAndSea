using NaughtyAttributes;
using System;
using UnityEngine;

public enum PlayerType
{
    Z_Velociraptor = 0,//—∏√Õ¡˙
}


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
}

[Serializable]
public struct PlayerInfo
{
    public PlayerType playerType;
    public string name;
    public int lv;
    public int exp;
    public int maxHp;
    public int hp;
    public int atkValue;
    public float walkSpeed;
    public int runSpeed;

    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;
}
