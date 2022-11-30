using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HatchItem : MonoBehaviour
{
    public Button EggSelectBtn;
    public Image EggIcon;
    public Button ConfirmBtn;
    public Text ConfirmInfo;
    public GameObject AdIcon;
    public GameObject StateInfo;
    public Text Info;
    public int btnIndex;   
    private void Start()
    {
        Messenger.AddListener("CurrentEgg", (int index) =>
        {          
            if (PlayerPrefs.GetInt("CurrentBtnIndex") == btnIndex)
            {
                EggIcon.sprite = EggTable.Instance.eggInfos[index].EggIcon;
                EggIcon.gameObject.SetActive(true);

                EggSelectBtn.enabled = false;
                ConfirmInfo.text = "快速孵化";
                AdIcon.gameObject.SetActive(true);
                StateInfo.SetActive(true);

                float t = EggTable.Instance.eggInfos[index].hatchTime;
                DOTween.To(() => t, x => t = x, 0, t)
                    .SetEase(Ease.Linear)
                    .OnUpdate(delegate
                    {
                        Info.text = "距离孵化时间还剩" + (int)t + "秒";
                    })
                    .OnComplete(delegate
                    {
                        Info.text = "距离孵化时间还剩0秒";
                        StateInfo.SetActive(false);
                        AdIcon.gameObject.SetActive(false);
                        ConfirmInfo.text = "孵化";
                       
                    });
                Info.text = "距离孵化时间还剩" + (int)t;
            }           
        });

        EggSelectBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            PlayerPrefs.SetInt("CurrentBtnIndex", btnIndex);
            HatchSystem.Instance.EggSelectPanel.gameObject.SetActive(true);            
        });
        ConfirmBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            switch (ConfirmInfo.text)
            {
                case "放置":
                    PlayerPrefs.SetInt("CurrentBtnIndex", btnIndex);
                    HatchSystem.Instance.EggSelectPanel.gameObject.SetActive(true);                   
                    break;
                case "快速孵化":
                    StateInfo.SetActive(false);
                    AdIcon.gameObject.SetActive(false);
                    ConfirmInfo.text = "孵化";
                    break;
                case "孵化":
                    EggSelectBtn.enabled = true;
                    HatchSystem.Instance.EggHatchPanel.gameObject.SetActive(true);
                    Messenger.Broadcast("EggOpen");
                    ConfirmInfo.text = "放置";
                    EggIcon.sprite = null;
                    EggIcon.gameObject.SetActive(false);
                    break;
            }                              
        });
    }   
}
