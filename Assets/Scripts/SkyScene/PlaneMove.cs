using UnityEngine;
using DG.Tweening;    

public class PlaneMove : MonoBehaviour
{
    public Transform OriginPos;//起始点
    public Transform TargetPos;//目标点  
    public float needTime = 6;
    Transform TmpTrans;
    public bool isAuto = true;
    public bool isBack = false;
    [HideInInspector]
    public GameObject Door;
    public bool isToSky = false;
    private void Start()
    {
        transform.position = OriginPos.position;
        if (isAuto)
            Move();
        if (Door)
            Door.SetActive(false);
    }

    private void Move()
    {
        TmpTrans = TargetPos;
        transform.DOMove(TmpTrans.position, needTime)
                .SetEase(Ease.Linear)
                .SetDelay(3)
                .OnComplete(delegate
                {
                    TmpTrans = OriginPos;
                    transform.DOMove(TmpTrans.position, needTime)
                    .SetEase(Ease.Linear)
                    .SetDelay(3)
                    .OnComplete(delegate
                    {
                        Move();
                    });
                });
    }
    private void OnTriggerEnter(Collider other)
    {
        if (isToSky)
        {
            if (LevelMgr.Instance.playerTable.lv >= 60)
            {
                TransPlane();
            }
            else
            {
                TipManager.Instance.ShowMissonTips("等级达到60级,方可启动八卦阵!");
            }
        }
        else
        {
            TransPlane();
        }       
    }

    void TransPlane()
    {
        if (isAuto == false)
        {
            if (isBack)
            {
                TmpTrans = OriginPos;
                transform.DOMove(TmpTrans.position, needTime)
                        .SetEase(Ease.Linear)
                        .SetDelay(2f)
                        .OnStart(delegate
                        {
                            PlayerCtrl.Instance.canMove = false;
                            PlayerCtrl.Instance._animator.Play("Idle_1");
                        })
                        .OnComplete(delegate
                        {
                            PlayerCtrl.Instance.canMove = true;
                            isBack = false;
                            if (Door)
                                Door.SetActive(false);
                        });
            }
            else
            {
                TmpTrans = TargetPos;
                transform.DOMove(TmpTrans.position, needTime)
                        .SetEase(Ease.Linear)
                        .SetDelay(2f)
                        .OnStart(delegate
                        {
                            PlayerCtrl.Instance.canMove = false;
                            PlayerCtrl.Instance._animator.Play("Idle_1");
                        })
                        .OnComplete(delegate
                        {
                            PlayerCtrl.Instance.canMove = true;
                            isBack = true;
                            if (Door)
                                Door.SetActive(true);
                        });
            }
        }
    }
}
