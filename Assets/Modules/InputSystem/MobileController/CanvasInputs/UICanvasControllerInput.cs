using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace StarterAssets
{
    public class UICanvasControllerInput : MonoBehaviour
    {
        [Header("镜头移动灵敏度")]
        public float Sensitivity = 2f;
        [Header("Output")]
        public StarterAssetsInputs starterAssetsInputs;
        public Button RunBtn;
        public Button SetBtn;
        public Button BookBtn;
        public Button ChallengeBtn;
        public GameObject ChallengeTip;
        public MyButton EvolveBtn;
        public Button EatBtn;
        public BtnWave bigUpWave;
        public Image SpeedCD;      
        float progress = 0;
        private void Start()
        {
            Speed();

            ChallengeTip.SetActive(false);
            Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
            Messenger.AddListener("EndToEat", delegate { EatBtn.gameObject.SetActive(false); });
            Messenger.AddListener("BigUpSuccess", delegate { EvolveBtn.gameObject.SetActive(false); });
            EvolveBtn.gameObject.SetActive(false);
            EatBtn.gameObject.SetActive(false);
            RunBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(12);
                PlayerCtrl.Instance.RunSpeed += OtherSetting.Instance.Speed;
                SpeedCD.DOFillAmount(0, 5).OnComplete(delegate 
                {
                    PlayerCtrl.Instance.RunSpeed = 6;
                    Speed();
                });                
            });
            SetBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
            BookBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
            ChallengeBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); ChallengeTip.SetActive(false); });
            EvolveBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(7);

                PlayerCtrl.Instance.canMove = false;
                Messenger.Broadcast("StartBigUp");
            });
            EatBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(4);              
                PlayerCtrl.Instance.Eat();               
            });
            Messenger.AddListener("CanEat", (bool isCanEat) => { EatBtn.gameObject.SetActive(isCanEat); });
            Messenger.AddListener("CanBigUp", delegate { EvolveBtn.gameObject.SetActive(true); GameManager.Instance.TipPanel.ShowTip(2); });
            TimeManager.DelayCallBack(0.05f, delegate 
            {
                if (PlayerTable.Instance.IsCanBig())//升阶条件
                    EvolveBtn.gameObject.SetActive(true);
            });
        }

        public void Speed()
        {
            RunBtn.enabled = false;
            SpeedCD.fillAmount = 0;
            SpeedCD.DOFillAmount(1, 5).OnComplete(delegate { RunBtn.enabled = true; });
        }
        public void VirtualMoveInput(Vector2 virtualMoveDirection)
        {           
            starterAssetsInputs.MoveInput(virtualMoveDirection);
        }

        public void VirtualLookInput(Vector2 virtualLookDirection)
        {           
            starterAssetsInputs.LookInput(virtualLookDirection* Sensitivity); 
        }

        public void VirtualJumpInput(bool virtualJumpState)
        {
            starterAssetsInputs.JumpInput(virtualJumpState);
        }

        public void VirtualSprintInput(bool virtualSprintState)
        {
            starterAssetsInputs.SprintInput(virtualSprintState);
        } 
        
        public void VirtualInteractInput(bool virtualInteractState)
        {
            starterAssetsInputs.InteractInput(virtualInteractState);
        }       
    }   
}
