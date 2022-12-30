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
}
