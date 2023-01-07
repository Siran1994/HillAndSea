using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TreeBossScene : MonoBehaviour
{
    public GameObject TimeLine;
    public GameObject Camera;
    public Camera camera;
    public GameObject TreeBossComing;
    public GameObject TreeBossDieing;

    private void Start()
    {
        TreeBossComing.SetActive(false);
        TreeBossDieing.SetActive(false);
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        yield return new WaitForSeconds(2);       
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossComing.SetActive(true);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        GameManager.Instance.SetCanvasAlpha(0);
        GameManager.Instance.gamePanel.ShowClassInfo("万年人参果树精", "真灵", "我是大树精我是大树精!");
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossComing.gameObject.SetActive(false);
        GameManager.Instance.SetCanvasAlpha(1);
    }
}
