using UnityEngine;

public class TargetPos : MonoBehaviour
{
    public GameObject HudTip;
    public TaskPosType taskPosType;

    private void Start()
    {
        Messenger.AddListener("ShowHudTip", (TaskPosType _taskPosType, bool isShow) =>
         {
             if (isShow&& taskPosType== _taskPosType)
                 HudTip.SetActive(true);
             else
                 HudTip.SetActive(false);
         });
    }
}
