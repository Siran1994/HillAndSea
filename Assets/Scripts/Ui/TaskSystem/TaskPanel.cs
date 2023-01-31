using DG.Tweening;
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

    public Transform TaskView;//任务列表
    public GameObject TaskPrefab;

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
            taskEdArrow.localRotation = Quaternion.Euler(0, 0, 180);
            TraceBtn.gameObject.SetActive(true);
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
        });
    }
    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.PlaySound(29);
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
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
}
