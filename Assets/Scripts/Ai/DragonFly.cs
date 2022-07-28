using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DragonFly : MonoBehaviour
{
    public Transform[] LinePos;  
    public GameObject Dragon; 
    List<Vector3> posList = new List<Vector3>();
    private void Start()
    {  
        for (int i = 0; i < LinePos.Length; i++)
        {
            posList.Add(LinePos[i].position);
        }

        TimeManager.DelayCallBack(1f, delegate
         {            
             Dragon.transform.DOPath(posList.ToArray(), 100)
             .OnComplete(delegate { Destroy(Dragon); });
             TimeManager.DelayCallBack(10, delegate
              {
                  Messenger.Broadcast("BossComing");
                  PlayerCtrl.Instance.ShowMissonTips("Ç°·½¾ÞÁúÀ´Ï®,Çë×¢Òâ¶ã±Ü!!!");
                  
              });
         });
    }
}
