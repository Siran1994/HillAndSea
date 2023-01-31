using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create TaskTable", fileName = "TaskTable")]
[Serializable]
public class TaskTable : ScriptableObject
{
    private static TaskTable instance;
    public static TaskTable Instance
    {
        get
        {
            if (instance == null)
            {
                TaskTable TaskTable = (TaskTable)Resources.Load("TaskTable");
                instance = TaskTable;
            }
            return instance;
        }
    }
    public TaskInfo[] taskInfos;

    public TaskInfo GetTaskInfo(int _taskId)
    {
        for (int i = 0; i < taskInfos.Length; i++)
        {
            if (taskInfos[i].taskId == _taskId)
            {
                return taskInfos[i];
            }
        }
        return taskInfos[taskInfos.Length - 1];
    }
}

[Serializable]
public struct TaskInfo
{
    public int taskId;
    public string taskName;
    public string taskDesc;
    public TaskPosType targetPos;
    public TaskItemType[] taskItemTypes;

}

