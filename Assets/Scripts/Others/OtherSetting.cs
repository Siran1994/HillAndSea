using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create OtherSetting", fileName = "OtherSetting")]
[Serializable]
public class OtherSetting : ScriptableObject
{
    private static OtherSetting instance;
    public static OtherSetting Instance
    {
        get
        {
            if (instance == null)
            {
                OtherSetting OtherSetting = (OtherSetting)Resources.Load("OtherSetting");
                instance = OtherSetting;
            }
            return instance;
        }
    }

    [Header("π÷ŒÔºÏ≤‚æ‡¿Î")]
    public float CanSeeEnemy = 15f;
}
