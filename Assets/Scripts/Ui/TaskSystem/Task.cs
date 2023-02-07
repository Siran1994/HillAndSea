using UnityEngine;
using UnityEngine.UI;

public class Task : MonoBehaviour
{
    public Toggle taskBtn;
    public Text taskName;
    public static int tmpTaskId = 0;
    void Start()
    {
        taskBtn.onValueChanged.AddListener(delegate
        {
            if (taskBtn.isOn)
            {
                MusicManager.Instance.PlaySound(12);
                var info = TaskSystem.Instance.taskTable.GetTaskInfo(int.Parse(gameObject.name));
                TaskSystem.Instance.taskPanel.ShowTaskInfo(info.taskName, info.taskDesc);//展示任务信息
                TaskSystem.Instance.taskPanel.ShowRewardList(info.taskRewards);//展示任务奖励列表
                tmpTaskId = info.taskId;
                Debug.Log("当前任务ID是: "+ info.taskId);
               // TaskSystem.Instance.TaskCheck(info.taskId);
            }
        });
    }
}
