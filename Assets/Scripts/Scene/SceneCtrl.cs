using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;

    public GameObject BigScene;
    public GameObject DesertScene;
    public GameObject ForestScene;
    public GameObject VolcanoScene;

    public Transform Player;

    private void Awake()
    {
        Instance = this;
    }


}
