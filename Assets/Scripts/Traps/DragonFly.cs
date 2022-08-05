using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class DragonFly : MonoBehaviour
{
    public Transform[] LinePos;  
    public GameObject Dragon;
    [Header("巨龙警告")]
    public Image DragonWarning;
    public Sprite[] sprites;

    List<Vector3> posList = new List<Vector3>();
    private void Start()
    {
        DragonWarning.gameObject.SetActive(false);

        for (int i = 0; i < LinePos.Length; i++)
        {
            posList.Add(LinePos[i].position);
        }


        BossComing();
        EggComing();
    }

    void BossComing()
    {
        TimeManager.DelayCallBack(OtherSetting.Instance.BossComing, delegate
        {
            Dragon.transform.localPosition = posList[0];
            Dragon.SetActive(true);
            Dragon.transform.DOPath(posList.ToArray(), 100).OnComplete(delegate { Dragon.SetActive(false); });
            TimeManager.DelayCallBack(10, delegate
            {               
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 1000;
                DragonWarning.sprite = sprites[0];
                DragonWarning.gameObject.SetActive(true);             
                DragonWarning.DOFade(1, 1)
                .OnComplete(delegate
                {
                    MusicManager.Instance.PlaySound(20);
                    DragonWarning.DOFade(0, 0.7f)
                    .OnComplete(delegate
                    {                       
                        DragonWarning.DOFade(1, 0.7f)
                       .OnComplete(delegate
                       {
                           MusicManager.Instance.PlaySound(20);
                           DragonWarning.DOFade(0, 0.7f).OnComplete(delegate
                           {
                               DragonWarning.DOFade(1, 0.7f)
                               .OnComplete(delegate
                               {
                                   MusicManager.Instance.PlaySound(20);
                                   DragonWarning.DOFade(0, 1).OnComplete(delegate
                                   {                                   
                                       Messenger.Broadcast("BossComing");
                                       DragonWarning.gameObject.SetActive(false);
                                       MusicManager.Instance.PlayMusic(4, 0);
                                   });
                               });
                           });
                       });
                    });
                });
            });
        });
    }

    void EggComing()
    {
        TimeManager.DelayCallBack(OtherSetting.Instance.EggComing, delegate
        {
            TimeManager.DelayCallBack(10, delegate
            {
                DragonWarning.sprite = sprites[1];
                DragonWarning.gameObject.SetActive(true);
                DragonWarning.DOFade(1, 1)
                .OnComplete(delegate
                {
                    MusicManager.Instance.PlaySound(20);
                    DragonWarning.DOFade(0, 0.7f)
                    .OnComplete(delegate
                    {
                        DragonWarning.DOFade(1, 0.7f)
                       .OnComplete(delegate
                       {
                           MusicManager.Instance.PlaySound(20);
                           DragonWarning.DOFade(0, 0.7f).OnComplete(delegate
                           {
                               DragonWarning.DOFade(1, 0.7f)
                               .OnComplete(delegate
                               {
                                   MusicManager.Instance.PlaySound(20);
                                   DragonWarning.DOFade(0, 1).OnComplete(delegate
                                   {
                                       Messenger.Broadcast("EggComing");
                                       DragonWarning.gameObject.SetActive(false);
                                       GameManager.Instance.ShowMissonTips("天降<color=#ffff00>神蛋</color>,吞噬可获得大量经验值!");                                     
                                   });
                               });
                           });
                       });
                    });
                });
            });
        });
    }
}
