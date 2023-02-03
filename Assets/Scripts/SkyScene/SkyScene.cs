using UnityEngine;
public class SkyScene : MonoBehaviour
{
    public static SkyScene Instance;
    public GameObject[] Fourinages;
    public GameObject TreeBossSceneDoor;
    public GameObject[] TimeLines;
    public GameObject CamereGo;  
    int Count = 0;
    public Transform FinalPos;
    private void Awake()
    {
        Instance = this;
    } 

    private void OnEnable()
    {
        for (int i = 0; i < Fourinages.Length; i++)
            Fourinages[i].SetActive(false);
        TreeBossSceneDoor.SetActive(false);
        Count = 0;
    }

    public void FourinagesDie(int index)
    {
        Count += 1;
        Debug.Log("当前解锁数量是: " + Count);
        switch (index)
        {
            case 0:
                GameManager.Instance.ShowMissonTips("完成白虎之试炼(" + Count + "/4)");
                ShowTimeLine(index);
                break;
            case 1:
                GameManager.Instance.ShowMissonTips("完成玄武之试炼(" + Count + "/4)");
                ShowTimeLine(index);
                break;
            case 2:
                GameManager.Instance.ShowMissonTips("完成朱雀之试炼(" + Count + "/4)");
                ShowTimeLine(index);
                break;
            case 3:
                GameManager.Instance.ShowMissonTips("完成青龙之试炼(" + Count + "/4)");
                ShowTimeLine(index);
                break;
        }
        if (Count >= 4)
        {
            Count = 4;           
            TimeManager.DelayCallBack(4f, delegate
            {
                GameManager.Instance.ShowMissonTips("完成全部试炼,云顶天宫已解锁,可从传送门进入!");
                SceneCtrl.Instance.Player.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                //打败四神兽任务
                TaskSystem.Instance.CheckTask(1021, 20);
            });

            for (int i = 0; i < Fourinages.Length; i++)
            {
                Fourinages[i].SetActive(true);
            }
            TreeBossSceneDoor.SetActive(true);
            ADManager._instance.onEvent("TreeBossDoor");
        }
    }

    void ShowTimeLine(int index)
    {       
        CamereGo.SetActive(true);      
        TimeLines[index].SetActive(true);        
        GameManager.Instance.SetCanvasAlpha(0);       
        TimeManager.DelayCallBack(3, delegate
         {
             for (int i = 0; i < TimeLines.Length; i++)
             {
                 TimeLines[i].SetActive(false);                
             }            
             CamereGo.SetActive(false);
             GameManager.Instance.SetCanvasAlpha(1);
             TimeManager.DelayCallBack(1, delegate
             {
                 Fourinages[index].SetActive(true);                 
             });
         });
    }
}
