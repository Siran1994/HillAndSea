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
        StartCoroutine(BossComing());

        Messenger.AddListener("BossDie", delegate
         {
             StartCoroutine(BossDie());
         });
    }

    IEnumerator BossComing()
    {
        yield return new WaitForSeconds(2);       
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossComing.SetActive(true);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        GameManager.Instance.SetCanvasAlpha(0);
        GameManager.Instance.gamePanel.ShowClassInfo("不死菩提树", "真灵", "有不死之国， 阿 姓，甘木是食!");
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossComing.gameObject.SetActive(false);
        GameManager.Instance.SetCanvasAlpha(1);
    }
    IEnumerator BossDie()
    {
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossDieing.SetActive(true);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        GameManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossDieing.gameObject.SetActive(false);
        GameManager.Instance.SetCanvasAlpha(1);
    }
}
