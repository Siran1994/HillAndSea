using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;

    //四个场景
    public GameObject BigScene;
    public GameObject DesertScene;
    public GameObject ForestScene;
    public GameObject VolcanoScene;

    //主场景返回点
    public Transform DesertSceneReturnPos;
    public Transform ForestSceneReturnPos;
    public Transform VolcanoSceneeturnPos;

    //主场景Boos传送门

    public Transform Player;
    public GameObject DesertSceneDoor;
    public GameObject ForestSceneDoor;
    public GameObject VolcanoSceneDoor;
    private void Awake()
    {
        Instance = this;
    }
}
