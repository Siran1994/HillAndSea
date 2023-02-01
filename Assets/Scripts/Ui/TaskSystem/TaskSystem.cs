using System.Collections.Generic;
using UnityEngine;

public class TaskSystem : MonoBehaviour
{
    public static TaskSystem Instance;
    public TaskTable taskTable;//任务列表
    public TaskPanel taskPanel;//任务信息展示界面
    public TaskTips taskTips;//主界面信息栏

    public List<TaskInfo> taskIngInfos = new List<TaskInfo>();//进行中的任务
    public List<TaskInfo> taskEdInfos = new List<TaskInfo>();//已完成的任务

    public int CurrentTaskId;//当前任务ID
   
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateTask();
        
    }  
    //任务展示
    public void ShowTask(int taskId)
    {
        var info = taskTable.GetTaskInfo(taskId);
        taskTips.SetTaskInfo(info.taskName, info.taskDesc);
    }

    //任务检测
    public void CheckTask(int TaskId, int Key)
    {
        if (CurrentTaskId == TaskId && taskTable.GetTaskInfo(TaskId).finishRequest == Key)
        {
            //任务完成,更新任务
            taskTable.SetTaskState(TaskId);
            UpdateTask();
        }
    }
    //任务更新
    public void UpdateTask()
    {
        if (taskIngInfos.Count > 0)
        {
            for (int i = taskIngInfos.Count - 1; i >= 0; i--)
            {               
                taskIngInfos.Remove(taskIngInfos[i]);
            }
        }
        if (taskEdInfos.Count > 0)
        {
            for (int i = taskEdInfos.Count - 1; i >= 0; i--)
            {
                taskEdInfos.Remove(taskEdInfos[i]);
            }
        }
        //任务检测
        for (int i = 0; i < taskTable.taskInfos.Length; i++)
        {
            if (taskTable.GetTaskState(taskTable.taskInfos[i].taskId) == 0)
            {                
                taskIngInfos.Add(taskTable.taskInfos[i]);
                CurrentTaskId = taskTable.taskInfos[i].taskId;
                taskTips.SetTaskInfo(taskTable.taskInfos[i].taskName, taskTable.taskInfos[i].taskDesc);


                return;
            }
            else
            {
                taskEdInfos.Add(taskTable.taskInfos[i]);
            }
        }
    }
    //目标地点指引
    public void TargetPosGuide(TaskPosType taskPosType)
    {
        switch (taskPosType)
        {
            case TaskPosType.None:
                break;
            case TaskPosType.星落崖:
                break;
            case TaskPosType.巨蝎传送门:
                break;
            case TaskPosType.苣澥海岸:
                break;
            case TaskPosType.白猿传送门:
                break;
            case TaskPosType.壶口平原:
                break;
            case TaskPosType.炎龙传送门:
                break;
            case TaskPosType.泙源港:
                break;
            case TaskPosType.巨鲲传送门:
                break;
            case TaskPosType.汜水原:
                break;
            case TaskPosType.九尾狐传送门:
                break;
            case TaskPosType.卧龙崖:
                break;
            case TaskPosType.刑天传送门:
                break;
            case TaskPosType.失落天宫传送门:
                break;
            case TaskPosType.四神兽领地:
                break;
            case TaskPosType.不死菩提树传送门:
                break;           
        }
    }

    //奖励发放
    public void PayReward(TaskItemType[] taskItemTypes)
    {

    }

}
