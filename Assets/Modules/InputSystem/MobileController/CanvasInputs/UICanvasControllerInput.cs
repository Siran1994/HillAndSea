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
        public Button EvolveBtn;
        public Button EatBtn;

        public static bool isRun = false;
        private void Start()
        {
            EvolveBtn.gameObject.SetActive(false);
            EatBtn.gameObject.SetActive(false);
            RunBtn.onClick.AddListener(delegate
            {
                Debug.Log("点击奔跑");
                isRun = !isRun;
            });

            SetBtn.onClick.AddListener(delegate 
            {
                Debug.Log("点击设置");
            });

            BookBtn.onClick.AddListener(delegate
            {
                Debug.Log("点击图鉴");
            });
            EvolveBtn.onClick.AddListener(delegate
            {
                Debug.Log("点击进化");
            });
            EatBtn.onClick.AddListener(delegate
            {
                Debug.Log("点击吞噬");
                PlayerCtrl.Instance.Eat();
                EatBtn.gameObject.SetActive(false);
                Messenger.Broadcast("StartToEat", true);
            });

            Messenger.AddListener("CanEat", (bool isCanEat)=>
             {
                 EatBtn.gameObject.SetActive(isCanEat);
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
