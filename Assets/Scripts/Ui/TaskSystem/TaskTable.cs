using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create TaskTable", fileName = "TaskTable")]
[Serializable]
public class TaskTable : ScriptableObject
{    
    public TaskInfo[] taskInfos;

    public TaskInfo GetTaskInfo(int _taskId)//根据ID查找任务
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

    public int GetTaskState(int _taskId)
    {
        return PlayerPrefs.GetInt(_taskId.ToString(), 0);
    }
    public void SetTaskState(int _taskId, int num = 1)
    {
        PlayerPrefs.SetInt(_taskId.ToString(), num); PlayerPrefs.Save();
    }
}

[Serializable]
public struct TaskInfo
{
    public int taskId;
    public string taskName;
    public string taskDesc;
    public bool isNeedPreTask;
    public int PreTaskId;
    public int lvRequest;
    //[HideInInspector]
    public int taskKey;
    //[HideInInspector]
    public TaskPosType targetPos;
    //[HideInInspector]
    public TaskReward[] taskRewards;
}
[Serializable]
public struct TaskReward
{    
    public TaskItemType taskItemType;
    public int count;
    public string eggName;
    public int eggCount;
    public string clipName;
    public int clipCount;
}

