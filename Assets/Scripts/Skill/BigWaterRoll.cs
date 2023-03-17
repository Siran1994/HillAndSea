using DG.Tweening;
using UnityEngine;

public class BigWaterRoll : MonoBehaviour
{
    public WaterRoll[] waterRolls;

    public DOTweenAnimation tweenAnimation;


    public void Start()
    {      
        Messenger.AddListener("Skill1", (Vector3 pos)=>
         {
             SetFree(true);
             transform.position = pos;
         });       
    }





    public void SetFree(bool isSetFree)
    {
        for (int i = 0; i < waterRolls.Length; i++)
        {
            waterRolls[i].gameObject.SetActive(isSetFree);             
        }
        if (isSetFree)
        {
            TimeManager.Instance.DelayCallBack(4, delegate
             {
                 tweenAnimation.DOPlay();
             });
        }
    }
}
