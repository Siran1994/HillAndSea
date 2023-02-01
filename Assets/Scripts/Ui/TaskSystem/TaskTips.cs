using UnityEngine;
using UnityEngine.UI;

public class TaskTips : MonoBehaviour
{
    public Button TaskBtn;
    public Text taskName;
    public Text taskDesc;
    void Start()
    {
        TaskBtn.onClick.AddListener(delegate
        {
            GameManager.Instance.taskPanel.gameObject.SetActive(true);
            PlayerCtrl.Instance.isGod = true;
        });       
    }

    public void SetTaskInfo(string _taskName, string _taskDesc)
    {
        taskName.text = _taskName;
        taskDesc.text = _taskDesc;
    }
}
