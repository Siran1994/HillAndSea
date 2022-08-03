using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BornPoint : MonoBehaviour
{
    public GameObject HudTip;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HudTip.SetActive(false);
        }
    }
}
