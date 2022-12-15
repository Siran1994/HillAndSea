using UnityEngine;
using DG.Tweening;    

public class PlaneMove : MonoBehaviour
{
    public Transform OriginPos;//起始点
    public Transform TargetPos;//目标点  
    public float needTime = 6;    

    private void Start()
    {
        transform.position = OriginPos.position;
        transform.DOMove(TargetPos.position, needTime)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo)
                .SetDelay(1);                
    }    
}
