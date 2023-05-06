using System.Collections;
using UnityEngine;

public class ThunderHit : MonoBehaviour
{
    public GameObject[] gameObjects;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            StartCoroutine(LightComing());
        }
    }
    IEnumerator LightComing()
    {
        gameObjects[Random.Range(0, 3)].SetActive(true);
        yield return new WaitForSeconds(1.5f);
        gameObjects[Random.Range(0, 3)].SetActive(true);
        yield return new WaitForSeconds(1.5f);
        gameObjects[Random.Range(0, 3)].SetActive(true);
        yield return new WaitForSeconds(1.5f);
        gameObjects[Random.Range(0, 3)].SetActive(true);
    }
}
