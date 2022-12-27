using NaughtyAttributes;
using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Create TaskItemTable", fileName = "TaskItemTable")]
[Serializable]
public class TaskItemTable : ScriptableObject
{
    private static TaskItemTable instance;
    public static TaskItemTable Instance
    {
        get
        {
            if (instance == null)
            {
                TaskItemTable TaskItemTable = (TaskItemTable)Resources.Load("TaskItemTable");
                instance = TaskItemTable;
            }
            return instance;
        }
    }

    [Header("任务道具")]
    [SerializeField]
    public TaskItemInfo[] taskItemInfos;

    public float GetTaskItemCount(string _taskitemName)
    {
        return PlayerPrefs.GetFloat(_taskitemName, 0);
    }
    public void SetTaskItemCount(string _taskitemName, float num = 0)
    {
        PlayerPrefs.SetFloat(_taskitemName, PlayerPrefs.GetFloat(_taskitemName, 0) + num); PlayerPrefs.Save();
    }
    public string GetTaskItemDescByName(string _taskitemName)
    {
        for (int i = 0; i < taskItemInfos.Length; i++)
        {
            if (_taskitemName == taskItemInfos[i].name)
            {
                return taskItemInfos[i].describe;
            }
        }
        return "";
    }
}

[Serializable]
public struct TaskItemInfo
{
    public TaskItemType taskItemType;//类型
    public QualityType qualityType;
    public string name;   //名字   
    public string describe;//描述        
    [ShowAssetPreview(64, 64)]
    public Sprite ItemIcon;//头像  
    [ShowAssetPreview(64, 64)]
    public Sprite SmallIcon;//小头像   
}
