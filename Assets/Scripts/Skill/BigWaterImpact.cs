using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BigWaterImpact : MonoBehaviour
{
    public WaterImpact waterImpact;
    public void Start()
    {
        Messenger.AddListener("Skill2", (Vector3 pos) =>
        {
            SetFree(true);
            transform.position = pos;
        });
    }

    public void SetFree(bool isSetFree)
    {
        waterImpact.gameObject.SetActive(isSetFree);
    }
}
