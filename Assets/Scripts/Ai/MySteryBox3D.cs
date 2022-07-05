using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MySteryBox3D : MonoBehaviour
{
 
    public void OnStartOpenBox()
    {
      //  SoundManager.instance.PlaySound("kejiCutTo", 0.7f);
    }

    public void OnOpenBoxEventListent()
    {
        Debug.Log("boxOpen");
       // SoundManager.instance.PlaySound("boxOpen");
    }
}
