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
        public MyButton EvolveBtn;
        public Button EatBtn;

        public static bool isRun = false;

        float progress = 0;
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
            EvolveBtn.OnDoubleClick.AddListener(delegate
            {
                Debug.Log("双击开始进化");
                progress += 0.05f;
                Messenger.Broadcast("StartToBigUp", progress);
            });
            EvolveBtn.OnLongPress.AddListener(delegate
            {
                Debug.Log("长按开始进化");
                if (EvolveBtn.IsDown)
                {
                    InvokeRepeating("LongPress", 0.6f, 0.6f);
                }
                else
                {
                    CancelInvoke("LongPress");
                }
               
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

            Messenger.AddListener("CanBigUp", () =>
            {
                EvolveBtn.gameObject.SetActive(true);
            });

        }


        void LongPress()
        {
            progress += 0.05f;
            if (progress>=1)
            {
                //progress = 0;
                CancelInvoke("LongPress");
                EvolveBtn.gameObject.SetActive(false);
            }
            Messenger.Broadcast("StartToBigUp", progress);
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
