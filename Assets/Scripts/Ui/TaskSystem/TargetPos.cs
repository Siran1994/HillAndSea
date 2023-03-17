using UnityEngine;

public class TargetPos : MonoBehaviour
{
    public GameObject HudTip;
    public TaskPosType taskPosType;
    bool _isShow = false;
    TaskPosType taskPos;
    private void Start()
    {
        Messenger.AddListener("ShowHudTip", (TaskPosType _taskPosType, bool isShow) =>
        {
            _isShow = isShow;
            taskPos = _taskPosType;
            if (isShow && taskPosType == _taskPosType)
                HudTip.SetActive(true);
            else
                HudTip.SetActive(false);
        });
    }

    private void OnEnable()
    {
        if (_isShow && taskPosType == taskPos)
            HudTip.SetActive(true);
        else
            HudTip.SetActive(false);
    }    
}
