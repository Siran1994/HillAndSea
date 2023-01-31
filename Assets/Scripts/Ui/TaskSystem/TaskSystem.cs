using UnityEngine;

public class TaskSystem : MonoBehaviour
{
    public static TaskSystem Instance;

    public TaskPanel taskPanel;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        //展示任务信息
        Messenger.AddListener("TaskId", (int taskId) =>
         {
             var info = TaskTable.Instance.GetTaskInfo(taskId);
             taskPanel.ShowTaskInfo(info.taskName,info.taskDesc);
         });
    }
}
