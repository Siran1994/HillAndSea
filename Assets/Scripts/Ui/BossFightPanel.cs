using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BossFightPanel : MonoBehaviour
{
    public Sprite[] BossIcons;
    public Image BossImg;
    public Image Progress;

    public Button ReturnBtn;
    public Button EnterBtn;

    public GameObject BtnEffect;
    private void Start()
    {        
        ReturnBtn.onClick.AddListener(delegate
        {
            gameObject.transform.DOScale(Vector3.zero, 0.5f)
            .OnComplete(delegate
            {
                gameObject.SetActive(true);
                BtnEffect.SetActive(true);
            });
            MusicManager.Instance.PlaySound(16);
        });
        Progress.DOFillAmount(1, 5).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo);       
    }   
    public void ShowBossChallengePanel(int index)
    {
        gameObject.SetActive(true);
        MusicManager.Instance.PlaySound(17);
        switch (index)
        {
            case 0:               
                BossImg.sprite = BossIcons[0];              
                EnterBtn.onClick.AddListener(delegate
                {
                    MusicManager.Instance.PlaySound(16);
                    this.gameObject.SetActive(false);
                    Messenger.Broadcast("EnterBossScene", 0);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 1:               
                BossImg.sprite = BossIcons[1];               
                EnterBtn.onClick.AddListener(delegate
                {
                    MusicManager.Instance.PlaySound(16);
                    this.gameObject.SetActive(false);
                    Messenger.Broadcast("EnterBossScene", 1);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 2:               
                BossImg.sprite = BossIcons[2];              
                EnterBtn.onClick.AddListener(delegate
                {
                    MusicManager.Instance.PlaySound(16);
                    this.gameObject.SetActive(false);
                    Messenger.Broadcast("EnterBossScene", 2);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
        }
    }
}
