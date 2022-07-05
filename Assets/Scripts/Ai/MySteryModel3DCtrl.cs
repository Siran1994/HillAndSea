using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MySteryModel3DCtrl : MonoBehaviour
{
    public GameObject weaponBox;
    public GameObject equipmentBox;

    public Animator atr;


    private void OnEnable()
    {
        atr.CrossFade("hand_Idle" , 0.05f , 0 , 0 , 0);
    }


    /// <summary>
    /// 打开手动画
    /// </summary>
    public void PlayOpenBoxHandAnim()
    {
        atr.CrossFade("hand_atk", 0.02f,0,0,0);
    }


    //打开箱子事件监听
    public void OpenBoxEventListener()
    {
        //SoundManager.instance.PlaySound("atkBox");
        if (weaponBox.activeInHierarchy)
        {
            Animator atr = weaponBox.GetComponent<Animator>();
            atr.CrossFade("openBox", 0, 0, 0, 0);
        }
        if (equipmentBox.activeInHierarchy)
        {
            Animator atr = equipmentBox.GetComponent<Animator>();
            atr.CrossFade("openBox", 0, 0, 0, 0);
        }
    }

    public void ResetBox()
    {
        if (weaponBox.activeInHierarchy)
        {
            Animator atr = weaponBox.GetComponent<Animator>();
            atr.CrossFade("boxIdle", 0, 0, 0, 0);
        }
        if (equipmentBox.activeInHierarchy)
        {
            Animator atr = equipmentBox.GetComponent<Animator>();
            atr.CrossFade("boxIdle", 0, 0, 0, 0);
        }
    }

}
