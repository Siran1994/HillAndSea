using UnityEngine;
using UnityEngine.UI;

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
        public static bool isRun = false;
        float progress = 0;
        private void Start()
        {
            ChallengeTip.SetActive(false);
            Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
            Messenger.AddListener("EndToEat", delegate { EatBtn.gameObject.SetActive(false); });
            Messenger.AddListener("BigUpSuccess", delegate { EvolveBtn.gameObject.SetActive(false); });
            EvolveBtn.gameObject.SetActive(false);
            EatBtn.gameObject.SetActive(false);
            RunBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(12);               
                isRun = !isRun;
                if (isRun)
                    PlayerCtrl.Instance.ShowMissonTips("切换为奔跑模式");
                else
                    PlayerCtrl.Instance.ShowMissonTips("切换为行走模式");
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
            Messenger.AddListener("CanBigUp", delegate { EvolveBtn.gameObject.SetActive(true); });
            TimeManager.DelayCallBack(0.05f, delegate 
            {
                if (PlayerTable.Instance.IsCanBig())//升阶条件
                    EvolveBtn.gameObject.SetActive(true);
            });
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
