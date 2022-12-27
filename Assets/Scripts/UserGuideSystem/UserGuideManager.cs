using UnityEngine;
using UnityEngine.UI;

public class UserGuideManager : MonoBehaviour
{
    public GameObject GuidePanel;
    public RecGuidence recGuidence;
    Button currBtn;
    private void Start()
    {
        Messenger.AddListener("EnterUserGuide", (Button btn,bool isFinishGuide) =>
         {
             currBtn = btn;
             recGuidence.Target = btn.GetComponent<Image>();                        
             GuidePanel.SetActive(true);
             btn.onClick.AddListener(CallBack);
             if (isFinishGuide)
             {
                 PlayerPrefs.SetInt("EnterUserGuide",1);
                 DestroyImmediate(gameObject);
             }
         });
        //Messenger.AddListener("EnterUserGuide", (Toggle btn, bool isFinishGuide) =>
        //{
        //    recGuidence.Target = btn.GetComponent<Image>();
        //    GuidePanel.SetActive(true);
        //    btn.onValueChanged.AddListener(delegate
        //    {
        //        recGuidence.Target = null;
        //        btn.onValueChanged.RemoveAllListeners();
        //        GuidePanel.SetActive(false);
        //    });
        //    if (isFinishGuide)
        //    {
        //        PlayerPrefs.SetInt("EnterUserGuide", 1);
        //        DestroyImmediate(gameObject);
        //    }
        //});
    }

    void CallBack()
    {
        recGuidence.Target = null;       
        currBtn.onClick.RemoveListener(CallBack);
        GuidePanel.SetActive(false);
    }

}
