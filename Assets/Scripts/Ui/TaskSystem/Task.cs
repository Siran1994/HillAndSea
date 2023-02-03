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
                var info = TaskSystem.Instance.taskTable.GetTaskInfo(int.Parse(gameObject.name));
                TaskSystem.Instance.taskPanel.ShowTaskInfo(info.taskName, info.taskDesc);
                TaskSystem.Instance.taskPanel.ShowRewardList(info.taskRewards);
            }
        });
    }
}
