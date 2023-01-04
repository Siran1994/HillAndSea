using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeBossScene : MonoBehaviour
{
    public GameObject TimeLine;
    public GameObject Camera;
    public GameObject TreeBossComing;
    public GameObject TreeBossDieing;

    private void Start()
    {
        TreeBossComing.SetActive(false);
        TreeBossDieing.SetActive(false);
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        Show();

    }

    private void Show()
    {
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossComing.SetActive(true);
        TimeManager.DelayCallBack(2.6f, delegate 
        {
            TimeLine.SetActive(false);
            Camera.SetActive(false);
            TreeBossComing.gameObject.SetActive(false);
        });
    }
}
