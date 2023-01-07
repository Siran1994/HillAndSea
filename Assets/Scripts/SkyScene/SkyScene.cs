using UnityEngine;
public class SkyScene : MonoBehaviour
{
    public GameObject[] Fourinages;
    public GameObject TreeBossSceneDoor;
    public GameObject[] TimeLines;
    public GameObject Camere;
    int Count = 0;
    void Start()
    {
        for (int i = 0; i < Fourinages.Length; i++)
            Fourinages[i].SetActive(false);
        TreeBossSceneDoor.SetActive(false);

        Messenger.AddListener("FourinagesDie", (int index) =>
        {
            Count += 1;
            Debug.Log("当前解锁数量是: "+ Count);          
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
            TimeManager.DelayCallBack(4f, delegate
             {
                 Fourinages[index].SetActive(true);
                 for (int i = 0; i < Fourinages.Length; i++)
                 {
                     if (Fourinages[i].activeInHierarchy == false)
                         TreeBossSceneDoor.SetActive(false);
                     else
                         TreeBossSceneDoor.SetActive(true);
                 }                 
                 if (Count >= 4)
                 {
                     Count = 4;
                     GameManager.Instance.ShowMissonTips("完成全部试炼,即将解锁云顶天宫!", 3);
                     for (int i = 0; i < Fourinages.Length; i++)
                     {
                         Fourinages[i].SetActive(true);
                     }
                     TreeBossSceneDoor.SetActive(true);
                 }                
             });           
        });
    }

    private void OnEnable()
    {
        for (int i = 0; i < Fourinages.Length; i++)
            Fourinages[i].SetActive(false);
        TreeBossSceneDoor.SetActive(false);
    }

    void ShowTimeLine(int index)
    {
        TimeLines[index].SetActive(true);
        Camere.SetActive(true);
        GameManager.Instance.SetCanvasAlpha(0);
        TimeManager.DelayCallBack(3, delegate
         {
             for (int i = 0; i < TimeLines.Length; i++)
             {
                 TimeLines[i].SetActive(false);
             }
             Camere.SetActive(false);
             GameManager.Instance.SetCanvasAlpha(1);
         });
    }
}
