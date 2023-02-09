using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskPanel : MonoBehaviour
{
    public Button taskIngBtn;//进行中任务
    public Transform taskIngArrow;
    bool isTaskIng = false;

    public Button taskEdBtn;//已完成任务
    public Transform taskEdArrow;
    bool isTaskEd = false;

    public Button exitBtn;//退出按钮

    public Button TraceBtn;//追踪按钮
    public Text TaskName;//任务名称
    public Text TaskDesc;//任务描叙

    [Header("任务视图")]
    public ScrollRect TaskView;//任务列表

    [Header("任务模版")]
    public GameObject TaskPrefab;

    [Header("奖励列表")]
    public GameObject RewardObj;
    [Header("奖励模版")]
    public GameObject RewardItem;

    void Start()
    {
        //进行中任务列表
        taskIngBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            isTaskIng = !isTaskIng;
            if (isTaskIng)
            {
                taskIngArrow.localRotation = Quaternion.Euler(0, 0, 0);
                taskEdBtn.transform.localPosition = new Vector3(150, -190f, 0);
                TaskView.gameObject.SetActive(true);
                TaskView.transform.localPosition = new Vector3(150, 218.5f, 0);                
            }
            else
            {
                taskIngArrow.localRotation = Quaternion.Euler(0, 0, 180);               
                taskEdBtn.transform.localPosition = new Vector3(150, 218.5f, 0);
                TaskView.gameObject.SetActive(false);
            }
            ShowTasks(0);
            taskEdArrow.localRotation = Quaternion.Euler(0, 0, 180);
            NoTask();
        });
        //已完成任务列表
        taskEdBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            isTaskEd = !isTaskEd;
            if (isTaskEd)
            {
                taskEdArrow.localRotation = Quaternion.Euler(0, 0, 0);
                TaskView.gameObject.SetActive(true);
                TaskView.transform.localPosition = new Vector3(150, 128.5f, 0);                
            }
            else
            {
                taskEdArrow.localRotation = Quaternion.Euler(0, 0, 180);
                TaskView.gameObject.SetActive(false);
            }
            ShowTasks(1);
            taskIngArrow.localRotation = Quaternion.Euler(0, 0, 180);
            taskEdBtn.transform.localPosition = new Vector3(150, 218.5f, 0);

            TraceBtn.gameObject.SetActive(false);
        });
        exitBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ClosePanel();
        });
        //任务追踪
        TraceBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            if (Task.tmpTaskId != 0)
                TaskSystem.Instance.CurrentTaskId = Task.tmpTaskId;
            TaskSystem.Instance.SetTask(TaskSystem.Instance.CurrentTaskId);
            ClosePanel();
        });
    }
    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.PlaySound(29);
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);

        TaskSystem.Instance.UpdateTask();
        //TaskSystem.Instance.UpdateLvTask(PlayerTable.Instance.lv);

        //默认展示
        if (TaskSystem.Instance.taskIngInfos.Count > 0)
        {
            isTaskIng = true;
            taskIngArrow.localRotation = Quaternion.Euler(0, 0, 0);
            taskEdBtn.transform.localPosition = new Vector3(150, -190f, 0);
            TaskView.gameObject.SetActive(true);
            TaskView.transform.localPosition = new Vector3(150, 218.5f, 0);
            ShowTasks(0);
        }
        else
            NoTask();
    }

    void NoTask()
    {
        if (TaskSystem.Instance.taskIngInfos.Count == 0)
        {
            ShowTaskInfo("无任务", "当前无任务");
            RewardObj.SetActive(false);
            TraceBtn.gameObject.SetActive(false);
        }       
    }
    void ClosePanel()
    {
        PlayerCtrl.Instance.isGod = false;
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate 
        { gameObject.SetActive(false); });        
    }
    public void ShowTaskInfo(string _taskName,string _taskDesc)
    {
        TaskName.text = _taskName;
        TaskDesc.text = _taskDesc;       
    }

    List<TaskInfo> TmpList = new List<TaskInfo>();
    List<GameObject> taskList = new List<GameObject>();
    void ShowTasks(int type = 0)//任务列表展示
    {
        if (taskList.Count > 0)
        {
            for (int i = taskList.Count - 1; i >= 0; i--)
            {
                Destroy(taskList[i]);
                taskList.Remove(taskList[i]);
            }
        }        
        if (type == 0) 
            TmpList = TaskSystem.Instance.taskIngInfos;//进行中任务列表
        else
            TmpList = TaskSystem.Instance.taskEdInfos;//已完成任务列表
       
        for (int i = 0; i < TmpList.Count; i++)
        {
            var go = Instantiate(TaskPrefab, TaskView.content);
            go.name = TmpList[i].taskId.ToString();
            go.SetActive(true);
            var task = go.GetComponent<Task>();
            task.taskName.text = TmpList[i].taskName;
            task.taskBtn.group = TaskView.content.GetComponent<ToggleGroup>();
            go.transform.localPosition = new Vector3(141, -i * 95, 0);
            TaskView.content.sizeDelta = new Vector2(0, TmpList.Count * 100);
            taskList.Add(go);            
        }
        if (taskList.Count > 0)
        {
            taskList[0].GetComponent<Task>().taskBtn.isOn = true;
            var info = TaskSystem.Instance.taskTable.GetTaskInfo(TmpList[0].taskId);
            ShowTaskInfo(info.taskName, info.taskDesc);
            ShowRewardList(info.taskRewards);
            if (info.taskId == 1023)
            {
                RewardObj.SetActive(false);
                TraceBtn.gameObject.SetActive(false);
            }
            else
            {
                RewardObj.SetActive(true);
                TraceBtn.gameObject.SetActive(true);
            }
        }            
    }
    List<GameObject> tasRewardItemkList = new List<GameObject>();
    public void ShowRewardList(TaskReward[] taskRewards)
    {
        if (tasRewardItemkList.Count > 0)
        {
            for (int i = tasRewardItemkList.Count - 1; i >= 0; i--)
            {
                Destroy(tasRewardItemkList[i]);
                taskList.Remove(tasRewardItemkList[i]);
            }
        }
        for (int i = 0; i < taskRewards.Length; i++)
        {
            var go = Instantiate(RewardItem, RewardObj.transform);
            go.SetActive(true);
            var item = go.GetComponent<RewardItem>();

            switch (taskRewards[i].taskItemType)
            {
                case TaskItemType.金币:                  
                case TaskItemType.经验:
                    var taskItemInfo = TaskSystem.Instance.itemTable.GetTaskItmeInfo(taskRewards[i].taskItemType);                  
                    item.Icon.sprite = taskItemInfo.ItemIcon;
                    item.Count.text = taskRewards[i].count.ToString();                  
                    break;
                case TaskItemType.异兽蛋:
                    var eggInfo = EggTable.Instance.GetEggInfo(taskRewards[i].name.ToEnum<EggType>());
                    item.Icon.sprite = eggInfo.EggSmallIcon;
                    item.Count.text = taskRewards[i].count.ToString();
                    break;
                case TaskItemType.异兽碎片:
                    var clipInfo = EggTable.Instance.GetClipInfoByName(taskRewards[i].name);
                    item.Icon.sprite = clipInfo.clipIcon;
                    item.Count.text = taskRewards[i].count.ToString();
                    break;
            }
            tasRewardItemkList.Add(go);
        }
    }   
}

