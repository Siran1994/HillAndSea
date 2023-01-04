using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeBossScene : MonoBehaviour
{
    public GameObject TreeBossComing;
    public GameObject TreeBossDieing;

    private void Start()
    {
        TreeBossComing.gameObject.SetActive(false);
        TreeBossDieing.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        TreeBossComing.gameObject.SetActive(true);
        TimeManager.DelayCallBack(2.6f, delegate { TreeBossComing.gameObject.SetActive(false); });
    }
}
