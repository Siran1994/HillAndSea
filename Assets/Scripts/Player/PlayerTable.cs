using NaughtyAttributes;
using System;
using UniRx;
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
            case PlayerType.仙羊:
                return playerInfos[0];
            case PlayerType.麒麟:
                return playerInfos[1];
            case PlayerType.地龙:
                return playerInfos[2];
            case PlayerType.迅猛龙:
                return playerInfos[3];           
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
   
    //public float HP
    //{
    //    get
    //    {
    //        return hp;
    //    }
    //    set
    //    {
    //        if (hp != value)
    //        {
    //            hp = value;                
    //            OnHpChanged();                
    //        }
    //    }
    //}

    //public void OnHpChanged()
    //{
    //    Debug.Log("Hp发生了变化");
    //}

}
