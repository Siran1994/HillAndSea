using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using cakeslice;

public class MaterialUtils: MonoBehaviour
{
    public static MaterialUtils instance = null;
    private int outlineLayer = 1;

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    /// <summary>
    /// ���3D���
    /// </summary>
    public void Add3DOutline(GameObject go)
    {
        Camera.main.GetComponent<OutlineEffect>().enabled = true;
        if(go.GetComponent<Outline>() == null && go.GetComponent<MeshRenderer>() != null) go.AddComponent<Outline>();
        if (go.GetComponent<Outline>())
        {
            OutlineEffect.Instance?.AddOutline(go.GetComponent<Outline>());
            go.GetComponent<Outline>().eraseRenderer = false;
        }
        // go.layer = outlineLayer;
        if (go.transform.childCount > 0)
        {
            for (int i = 0; i < go.transform.childCount; i++)
            {
                // go.transform.GetChild(i).gameObject.layer = outlineLayer;
                if (go.transform.GetChild(i).GetComponent<Outline>() == null && go.transform.GetChild(i).GetComponent<MeshRenderer>() != null) go.transform.GetChild(i).gameObject.AddComponent<Outline>();
                if (go.transform.GetChild(i).GetComponent<Outline>())
                {
                    OutlineEffect.Instance?.AddOutline(go.transform.GetChild(i).GetComponent<Outline>());
                    go.transform.GetChild(i).GetComponent<Outline>().eraseRenderer = false;
                }
            }
        }
    }

    /// <summary>
    /// �Ƴ�3D���
    /// </summary>
    public void Remove3DOutline(GameObject go)
    {
        //go.layer = 0;
        Camera.main.GetComponent<OutlineEffect>().enabled = false;
        if (go.GetComponent<Outline>() != null)
        {
            go.GetComponent<Outline>().eraseRenderer = true;
            OutlineEffect.Instance?.RemoveOutline(go.GetComponent<Outline>());
        }
        if (go.transform.childCount > 0)
        {
            for (int i = 0; i < go.transform.childCount; i++)
            {
                //go.transform.GetChild(i).gameObject.layer = 0;
                if (go.transform.GetChild(i).GetComponent<Outline>())
                {
                    OutlineEffect.Instance?.RemoveOutline(go.transform.GetChild(i).GetComponent<Outline>());
                    go.transform.GetChild(i).GetComponent<Outline>().eraseRenderer = true;
                }
            }
        }
    }


}
