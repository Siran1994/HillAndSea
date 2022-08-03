using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class DragonFly : MonoBehaviour
{
    public Transform[] LinePos;  
    public GameObject Dragon;
    [Header("¾ÞÁú¾¯¸æ")]
    public Image DragonWarning;
    List<Vector3> posList = new List<Vector3>();
    private void Start()
    {
        DragonWarning.gameObject.SetActive(false);

        for (int i = 0; i < LinePos.Length; i++)
        {
            posList.Add(LinePos[i].position);
        }

        BossComing();
    }

    void BossComing()
    {
        TimeManager.DelayCallBack(OtherSetting.Instance.BossComing, delegate
        {
            Dragon.transform.localPosition = posList[0];
            Dragon.SetActive(true);
            Dragon.transform.DOPath(posList.ToArray(), 100).OnComplete(delegate 
            {
                Dragon.SetActive(false);
                BossComing();
            });
            GameManager.Instance.TipPanel.ShowTip(1);
            TimeManager.DelayCallBack(10, delegate
            {               
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 1000;
                DragonWarning.gameObject.SetActive(true);
                TimeManager.DelayCallBack(0.3f, delegate { MusicManager.Instance.PlaySound(20); });
                DragonWarning.DOFade(1, 1)
                .OnComplete(delegate
                {
                    DragonWarning.DOFade(0, 0.7f)
                    .OnComplete(delegate
                    {
                        DragonWarning.DOFade(1, 0.7f)
                       .OnComplete(delegate
                       {
                           DragonWarning.DOFade(0, 0.7f).OnComplete(delegate
                           {
                               DragonWarning.DOFade(1, 0.7f)
                               .OnComplete(delegate
                               {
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
}
