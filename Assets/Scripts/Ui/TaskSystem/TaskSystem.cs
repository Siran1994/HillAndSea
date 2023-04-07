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

    public int CurrentTaskId = 1001;//当前任务ID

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
        taskTips.SetTaskInfo(info.taskName, info.taskDesc);//设置任务信息
       
        Messenger.Broadcast("ShowHudTip", info.targetPos, true); //显示当前任务指引

        TaskCheck(taskId);//任务完成条件检测
    }

    //任务检测
    int i = -3;
    public void CheckTask(int TaskId, int Key)
    {
        if (CurrentTaskId == TaskId && taskTable.GetTaskInfo(TaskId).taskKey == Key)
        {
            i += 3;
            //任务完成,设置状态
            taskTable.SetTaskState(TaskId);
            Messenger.Broadcast("ShowHudTip", taskTable.GetTaskInfo(TaskId).targetPos, false);
            //完成提示
            TimeManager.Instance.DelayCallBack(i, delegate
            {
                MusicManager.Instance.PlaySound(39);
                TipManager.Instance
                .ShowUnLockedTips(taskTable.GetTaskInfo(TaskId).taskName, "任务完成", 1, delegate
                {
                    //发放奖励 
                    PayReward(TaskId);
                    //更新任务
                    UpdateTask();
                    TimeManager.Instance.DelayCallBack(2, delegate { taskPanel.UpdateTask(); });
                    i = 0;
                });
            });
        }
        else
        {
            //更新任务
            UpdateTask();
            TimeManager.Instance.DelayCallBack(2, delegate { taskPanel.UpdateTask(); });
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
                if (taskTable.taskInfos[i].isNeedPreTask == false) //没有前置任务
                {
                    if (LevelMgr.Instance.playerTable.lv >= taskTable.taskInfos[i].lvRequest)
                    {
                        taskIngInfos.Add(taskTable.taskInfos[i]);//未完成任务列表
                    }
                }
                else //有前置任务
                {                   
                    if (CheckPreTask(taskTable.taskInfos[i].PreTaskId))
                    {
                        taskIngInfos.Add(taskTable.taskInfos[i]);//未完成任务列表                                         
                    }                   
                }
            }
            else
                taskEdInfos.Add(taskTable.taskInfos[i]);//已完成任务列表
        }
        if (taskIngInfos.Count != 0)
        {
            CurrentTaskId = taskIngInfos[taskIngInfos.Count - 1].taskId;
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

    //特殊任务检测
    public void TaskCheck(int TaskId)
    {
        //升级任务检测
        LvTaskCheck(TaskId, LevelMgr.Instance.playerTable.lv);
        //进化任务检测
        BigUpCheck(TaskId, LevelMgr.Instance.playerTable.stateType);
        //Boss击杀任务检测
        BossKillCheck(TaskId);
    }
    //等级目标任务检测
    public void LvTaskCheck(int TaskId, int lv)
    {
        switch (TaskId)
        {
            case 1002: //10
                if (lv >= 10)
                    CheckTask(TaskId, 2);
                break;
            case 1006://20
                if (lv >= 20)
                    CheckTask(TaskId, 6);
                break;
            case 1009://30
                if (lv >= 30)
                    CheckTask(TaskId, 9);
                break;
            case 1012://40
                if (lv >= 40)
                    CheckTask(TaskId, 12);
                break;
            case 1015://50
                if (lv >= 50)
                    CheckTask(TaskId, 15);
                break;
            case 1018://60
                if (lv >= 60)
                    CheckTask(TaskId, 18);
                break;
        }
    }
    public void LvTaskCheck(int lv)//等级任务检测
    {
        if (lv >= 10 && lv < 20)
            CheckTask(1002, 2);
        if (lv >= 20 && lv < 30)
            CheckTask(1006, 6);
        if (lv >= 30 && lv < 40)
            CheckTask(1009, 9);
        if (lv >= 40 && lv < 50)
            CheckTask(1012, 12);
        if (lv >= 50 && lv < 60)
            CheckTask(1015, 15);
        if (lv >= 60)
            CheckTask(1018, 18);
    }
    //进阶任务检查
    public void BigUpCheck(int TaskId, StateType stateType)
    {
        switch (TaskId)
        {
            case 1003:
                if (LevelMgr.Instance.playerTable.stateType >= StateType.猛兽)
                    //进阶任务
                    CheckTask(1003, 3);
                break;
            case 1007:
                if (LevelMgr.Instance.playerTable.stateType >= StateType.荒兽)
                    //进阶任务
                    CheckTask(1007, 7);
                break;
            case 1010:
                if (LevelMgr.Instance.playerTable.stateType >= StateType.幻兽)
                    //进阶任务
                    CheckTask(1010, 10);
                break;
            case 1013:
                if (LevelMgr.Instance.playerTable.stateType >= StateType.神兽)
                    //进阶任务
                    CheckTask(1013, 13);
                break;
            case 1016:
                if (LevelMgr.Instance.playerTable.stateType >= StateType.真灵)
                    //进阶任务
                    CheckTask(1016, 16);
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
                    CheckTask(1004, 4);
                break;
            case 1008:
                if (PlayerPrefs.GetInt("ApeIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1008, 8);
                break;
            case 1011:
                if (PlayerPrefs.GetInt("DarIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1011, 11);
                break;
            case 1014:
                if (PlayerPrefs.GetInt("KunIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1014, 14);
                break;
            case 1017:
                if (PlayerPrefs.GetInt("FoxIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1017, 17);
                break;
            case 1019:
                if (PlayerPrefs.GetInt("SkyHitDie", 0) == 1)
                    //打败Boss任务
                    CheckTask(1019, 19);
                break;
            case 1022:
                if (PlayerPrefs.GetInt("TreeBossIsDead", 0) == 1)
                    //打败Boss任务
                    CheckTask(1022, 22);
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
                    case TaskItemType.经验:
                        Messenger.Broadcast("UpdatePlayerExp", info.taskRewards[i].count);
                        break;
                    case TaskItemType.异兽蛋:
                        switch (info.taskRewards[i].name)
                        {
                            case "熔岩蛋":
                                DataManager.Instance.eggTable.SetEggCount("熔岩蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,3> <color=#ffffff>熔岩蛋x1</color>!");
                                break;
                            case "玄冥蛋":
                                DataManager.Instance.eggTable.SetEggCount("玄冥蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,4> <color=#3073cf>玄冥蛋x1</color>!");
                                break;
                            case "鳞甲蛋":
                                DataManager.Instance.eggTable.SetEggCount("鳞甲蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,5> <color=#be30cf>鳞甲蛋x1</color>!");
                                break;
                            case "火龙蛋":
                                DataManager.Instance.eggTable.SetEggCount("火龙蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,6> <color=#e3a31b>火龙蛋x1</color>!");
                                break;
                            case "碧炎蛋":
                                DataManager.Instance.eggTable.SetEggCount("碧炎蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,7> <color=#e3a31b>碧炎蛋x1</color>!");
                                break;
                            case "结晶蛋":
                                DataManager.Instance.eggTable.SetEggCount("结晶蛋", 1);
                                TipManager.Instance.ShowMissonTips("恭喜获得<t=1,8> <color=#e3a31b>结晶蛋x1</color>!");
                                break;
                        }
                        break;
                    case TaskItemType.异兽碎片:
                        DataManager.Instance.eggTable.SetClipCount(info.taskRewards[i].name, info.taskRewards[i].count);
                        TipManager.Instance.ShowMissonTips("恭喜获得<color=#e3a31b>" + info.taskRewards[i].name + "x" + info.taskRewards[i].count + "</color>!");
                        break;                                     
                }
            }
        }        
    }
}
