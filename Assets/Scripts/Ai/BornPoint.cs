using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BornPoint : MonoBehaviour
{
    public GameObject HudTip;
    public string PointName;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HudTip.SetActive(false);
            PlayerPrefs.SetInt(PointName, 1);
        }
    }
}
