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
        GameManager.Instance.gamePanel.ShowClassInfo("万年人参果树精", "真灵", "刑天与帝至此争神，帝断其首，葬之常羊之山。乃以乳为目，以脐为口，操干戚以舞");
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossComing.gameObject.SetActive(false);
        GameManager.Instance.SetCanvasAlpha(1);
    }
}
