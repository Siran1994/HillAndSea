using UnityEngine;
using UnityEngine.UI;

public class EggHatchPanel : MonoBehaviour
{
    [Header("角色碎片信息")]
    public Transform RoleInfo;
    public Image clipIcon;
    public Text clipName;
    public Image Quality;
    public Image collectProgress;
    public Text collectProgressTxt;

    [Header("角色碎片列表")]
    public Transform RoleClipList;
    public Image[] clips;
    public Text[] clipCounts;


}
