using System.Collections.Generic;
using UnityEngine;
public class TaskSystem : MonoBehaviour
{
    public static TaskSystem Instance;
    [Header("任务信息表")]
    public TaskTable taskTable;//任务列表
    [Header("道具消耗品表")]
    public TaskItemTable itemTable;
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
    public void SetTask(int taskId)
    {
        TaskInfo info = taskTable.GetTaskInfo(taskId);
        taskTips.SetTaskInfo(info.taskName, info.taskDesc);
        //显示当前任务指引
        Messenger.Broadcast("ShowHudTip", info.targetPos, true);
        //升级任务检测
        LvTaskCheck(CurrentTaskId, PlayerTable.Instance.lv);
        //进化任务检测
        BigUpCheck(CurrentTaskId, PlayerTable.Instance.stateType);
        //Boss击杀任务检测
        BossKillCheck(CurrentTaskId);
    }

    //任务检测
    public void CheckTask(int TaskId, int Key)
    {
        if (CurrentTaskId == TaskId && taskTable.GetTaskInfo(TaskId).taskKey == Key)
        {
            //任务完成,设置状态
            taskTable.SetTaskState(TaskId);
            Messenger.Broadcast("ShowHudTip", taskTable.GetTaskInfo(TaskId).targetPos, false);
            //完成提示
            GameManager.Instance
                .gamePanel.UnLockedTips
                .ShowUnLockedTips(taskTable.GetTaskInfo(TaskId).taskName, "任务完成", 1,delegate 
                {
                    //发放奖励 
                    PayReward(TaskId);
                    //更新任务
                    UpdateTask();
                });            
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
                if (taskTable.taskInfos[i].isNeedPreTask == false)//有前置任务
                {
                    if (PlayerTable.Instance.lv >= taskTable.taskInfos[i].lvRequest)
                    {
                        taskIngInfos.Add(taskTable.taskInfos[i]);//未完成任务列表
                    }
                }
                else
                {
                    //需要测试----------------------------------------------------------------------
                    if (CheckPreTask(taskTable.taskInfos[i].PreTaskId))
                    {
                        taskIngInfos.Add(taskTable.taskInfos[i]);//未完成任务列表
                        if (taskIngInfos.Count != 0)
                        {
                            CurrentTaskId = taskIngInfos[0].taskId;
                            //展示当前任务信息
                            SetTask(CurrentTaskId);
                        }
                        else
                            NoTask();
                        return;
                    }                   
                }
            }
            else
                taskEdInfos.Add(taskTable.taskInfos[i]);//已完成任务列表
        }

        if (taskIngInfos.Count != 0)
        {
            CurrentTaskId = taskIngInfos[0].taskId;
            //展示当前任务信息
            SetTask(CurrentTaskId);
        }
        else
            NoTask();
    }

    //任务全部完成
    public void NoTask()
    {
        taskTips.SetTaskInfo("无任务", "当前无任务");
    }
    //检测前置任务
    public bool CheckPreTask(int preTaskId)
    {
        if (taskTable.GetTaskState(preTaskId) == 1)
            return true;
        return false;
    }
    //等级目标任务检测
    public void LvTaskCheck(int TaskId, int lv)
    {
        switch (TaskId)
        {
            case 1002: //10
                if (lv >= 10)
                {
                    CheckTask(TaskId, 1);
                }
                break;
            case 1006://20
                if (lv >= 20)
                {
                    CheckTask(TaskId, 5);
                }
                break;
            case 1009://30
                if (lv >= 30)
                {
                    CheckTask(TaskId, 8);
                }
                break;
            case 1012://40
                if (lv >= 40)
                {
                    CheckTask(TaskId, 11);
                }
                break;
            case 1015://50
                if (lv >= 50)
                {
                    CheckTask(TaskId, 14);
                }
                break;
            case 1018://60
                if (lv >= 60)
                {
                    CheckTask(TaskId, 17);
                }
                break;
        }
    }

    //进阶任务检查
    public void BigUpCheck(int TaskId, StateType stateType)
    {
        switch (TaskId)
        {
            case 1003:
                if (PlayerTable.Instance.stateType >= StateType.猛兽)
                    //进阶任务
                    CheckTask(1003, 2);
                break;
            case 1007:
                if (PlayerTable.Instance.stateType >= StateType.荒兽)
                    //进阶任务
                    CheckTask(1007, 6);
                break;
            case 1010:
                if (PlayerTable.Instance.stateType >= StateType.幻兽)
                    //进阶任务
                    CheckTask(1010, 9);
                break;
            case 1013:
                if (PlayerTable.Instance.stateType >= StateType.神兽)
                    //进阶任务
                    CheckTask(1013, 12);
                break;
            case 1016:
                if (PlayerTable.Instance.stateType >= StateType.真灵)
                    //进阶任务
                    CheckTask(1016, 15);
                break;
        }
    }
    //Boss击杀任务检测
    public void BossKillCheck(int TaskId)
    {
        switch(TaskId)
        {
            case 1004:
                if (PlayerPrefs.GetInt("ScoIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1004, 3);
                break;
            case 1008:
                if (PlayerPrefs.GetInt("ApeIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1008, 7);
                break;
            case 1011:
                if (PlayerPrefs.GetInt("DarIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1011, 10);
                break;
            case 1014:
                if (PlayerPrefs.GetInt("KunIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1014, 13);
                break;
            case 1017:
                if (PlayerPrefs.GetInt("FoxIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1017, 16);
                break;
            case 1019:
                if (PlayerPrefs.GetInt("SkyHitDie", 0) == 1)
                    //打败Boss任务
                    CheckTask(1019, 18);
                break;
            case 1022:
                if (PlayerPrefs.GetInt("TreeBossIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1022, 21);
                break;
        }

    }


    //奖励发放
    public void PayReward(int _taskId)
    {
        //当前任务信息
        var info = taskTable.GetTaskInfo(_taskId);
        //当前任务奖励列表
        if (info.taskRewards.Length > 0)
        {
            for (int i = 0; i < info.taskRewards.Length; i++)
            {
                switch (info.taskRewards[i].taskItemType)
                {
                    case TaskItemType.金币:                                          
                        Messenger.Broadcast("UpdateCoin", info.taskRewards[i].count);
                        break;
                    case TaskItemType.经验丹:
                        Messenger.Broadcast("UpdatePlayerExp", info.taskRewards[i].count);
                        break;
                    case TaskItemType.攻击丹:
                        break;
                    case TaskItemType.防御丹:
                        break;
                    case TaskItemType.治愈丹:
                        break;
                    case TaskItemType.金灵珠:
                        break;
                    case TaskItemType.木灵珠:
                        break;
                    case TaskItemType.水灵珠:
                        break;
                    case TaskItemType.火灵珠:
                        break;
                    case TaskItemType.土灵珠:
                        break;
                    case TaskItemType.None:
                        break;                  
                }
            }
        }        
    }
}
