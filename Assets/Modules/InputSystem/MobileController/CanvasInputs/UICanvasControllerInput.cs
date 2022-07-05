using System;
using UniRx;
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
                if (isRun)
                    PlayerCtrl.Instance.ShowMissonTips("切换为奔跑模式");
                else
                    PlayerCtrl.Instance.ShowMissonTips("切换为行走模式");
            });

            SetBtn.onClick.AddListener(delegate 
            {
                Debug.Log("点击设置");
            });

            BookBtn.onClick.AddListener(delegate
            {
                Debug.Log("点击图鉴");
            });           

            //EvolveBtn.OnDoubleClick.AddListener(delegate
            //{
            //    Debug.Log("双击开始进化");
            //    progress += 0.12f;
            //    Messenger.Broadcast("StartToBigUp", progress);
            //    PlayerCtrl.Instance.canMove = false;
            //});
            //EvolveBtn.OnLongPress.AddListener(delegate
            //{
            //    Debug.Log("长按开始进化");
            //    PlayerCtrl.Instance.canMove = false;
            //    if (EvolveBtn.IsDown)
            //    {
            //        InvokeRepeating("LongPress", 0f, 0f);
            //    }
            //    else
            //    {
            //        CancelInvoke("LongPress");
            //    }               
            //});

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


            Observable.Timer(TimeSpan.FromSeconds(0.1f))
               .Subscribe(delegate
               {
                   if (PlayerCtrl.Instance.currentPlayerData.lv >= 10)
                   {
                       EvolveBtn.gameObject.SetActive(true);
                   }
               });
        }


        private void Update()
        {
            if (EvolveBtn.gameObject.activeInHierarchy)
            {
                if (EvolveBtn.IsDown)
                {
                    Debug.Log("按下");
                    PlayerCtrl.Instance.canMove = false;
                    progress += Time.deltaTime * 0.25f;

                    if (Time.frameCount % 5 == 0)
                        bigUpWave.PlayAni();

                    if (progress >= 1)
                    {
                        EvolveBtn.IsDown = false;
                        EvolveBtn.gameObject.SetActive(false);
                        progress = 1;
                        Observable.Timer(TimeSpan.FromSeconds(1f))
                       .Subscribe(delegate
                       {
                           progress = 0;
                       });
                    }
                    Messenger.Broadcast("StartToBigUp", progress,true);
                }
                else
                {
                    if (progress > 0)
                    {
                        Debug.Log("抬起");
                        progress -= Time.deltaTime;
                        if (progress <= 0)
                        {
                            progress = 0;
                            EvolveBtn.gameObject.SetActive(true);

                            PlayerCtrl.Instance.canMove = transform;
                        }
                        Messenger.Broadcast("StartToBigUp", progress,false);
                    }
                }
            }
        }

        public BtnWave bigUpWave;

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
