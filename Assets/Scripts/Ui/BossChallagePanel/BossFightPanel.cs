using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BossFightPanel : MonoBehaviour
{
    public Sprite[] BossIcons;
    public Image BossImg;
    public Image Progress;
    public Image Bg;
    public Transform Node;

    public Button ReturnBtn;
    public Button EnterBtn;

    public GameObject BossFightBtn;
    public GameObject BtnEffect;
    private void Start()
    {
        Bg.DOFade(0, 0.2f);
        ReturnBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("firstClickLater");
            Bg.DOFade(0, 0.1f);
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
        ADManager._instance.onEvent("firstBossChallengeGuidance");
        gameObject.SetActive(true);
        Bg.DOFade(0.8f, 1);
        Node.DOLocalMoveY(0, 1f).SetEase(Ease.OutBounce);
        MusicManager.Instance.PlaySound(22);
        switch (index)
        {
            case 0:               
                BossImg.sprite = BossIcons[0];              
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("firstClickBossChallenge");
                    MusicManager.Instance.PlaySound(23);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾ÞÐ«);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 1:               
                BossImg.sprite = BossIcons[1];               
                EnterBtn.onClick.AddListener(delegate
                {
                     ADManager._instance.onEvent("secondClickBossChallenge");
                    MusicManager.Instance.PlaySound(23);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.°×Ô³);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 2:
                BossImg.sprite = BossIcons[2];
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("thirdClickBossChallenge");                   
                    MusicManager.Instance.PlaySound(23);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.»ðÁú);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 3:               
                BossImg.sprite = BossIcons[3];              
                EnterBtn.onClick.AddListener(delegate
                {
                    ADManager._instance.onEvent("fourthClickBossChallenge");
                    MusicManager.Instance.PlaySound(23);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾Þöï);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
            case 4:
                BossImg.sprite = BossIcons[4];
                EnterBtn.onClick.AddListener(delegate
                {                    
                    MusicManager.Instance.PlaySound(23);
                    gameObject.SetActive(false);
                    SceneCtrl.Instance.EnterBossRoom(BossSceneId.¾ÅÎ²ºü);
                    EnterBtn.onClick.RemoveAllListeners();
                });
                break;
        }
    }
}
