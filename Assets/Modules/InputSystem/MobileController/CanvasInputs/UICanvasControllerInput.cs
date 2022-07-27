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
        public MyButton EvolveBtn;
        public Button EatBtn;
        public BtnWave bigUpWave;
        public static bool isRun = false;
        float progress = 0;
        private void Start()
        {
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
            ChallengeBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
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
        //private void Update()
        //{
        //    if (EvolveBtn.gameObject.activeInHierarchy)
        //    {
        //        if (EvolveBtn.IsDown)
        //        {                   
        //            PlayerCtrl.Instance.canMove = false;
        //            progress += Time.deltaTime * OtherSetting.Instance.BigUpSpeed;

        //            if (Time.frameCount % 5 == 0)
        //                bigUpWave.PlayAni();

        //            if (progress >= 1)
        //            {
        //                EvolveBtn.IsDown = false;
        //                EvolveBtn.gameObject.SetActive(false);
        //                progress = 1;
        //                TimeManager.DelayCallBack(1f, delegate { progress = 0; });
        //            }
        //            Messenger.Broadcast("StartToBigUp", progress,true);
        //        }
        //        else
        //        {                   
        //            if (progress > 0)
        //            {                     
        //                progress -= Time.deltaTime;
        //                if (progress <= 0)
        //                {
        //                    progress = 0;
        //                    EvolveBtn.gameObject.SetActive(true);

        //                    PlayerCtrl.Instance.canMove = transform;
        //                }
        //                Messenger.Broadcast("StartToBigUp", progress,false);
        //            }
        //        }
        //    }
        //}

       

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
