using UnityEngine;
using DG.Tweening;    

public class PlaneMove : MonoBehaviour
{
    public Transform OriginPos;//起始点
    public Transform TargetPos;//目标点  
    public float needTime = 6;
    Transform TmpTrans;
    private void Start()
    {
        transform.position = OriginPos.position;       
        Move();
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
}
