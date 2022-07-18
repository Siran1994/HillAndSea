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

    public Skybox skybox;
    float v = 176f;
    private void FixedUpdate()
    {
        v += Time.fixedDeltaTime*0.5f;
        if (v >= 360)
            v = 0;
        skybox.material.SetFloat("_Rotation", v);
    }

    private void Start()
    {
        if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            DesertSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            ForestSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            VolcanoSceneDoor.SetActive(true);
    }
}
