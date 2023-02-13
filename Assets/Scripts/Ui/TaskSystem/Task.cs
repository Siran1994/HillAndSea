using UnityEngine;
using UnityEngine.UI;

public class Task : MonoBehaviour
{
    public Toggle taskBtn;
    public Text taskName;   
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
                if (TaskSystem.Instance.taskPanel.isTaskIng && TaskSystem.Instance.taskPanel.isTaskEd == false)
                {
                    TaskSystem.Instance.CurrentTaskId = info.taskId;
                    Debug.Log("当前任务ID是: " + TaskSystem.Instance.CurrentTaskId);
                    TaskSystem.Instance.TaskCheck(info.taskId);//任务完成条件检测  
                }
            }
        });
    }
}
