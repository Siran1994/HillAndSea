using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class TreeBossScene : MonoBehaviour
{
    public GameObject TimeLine;
    public GameObject Camera;
    public Camera camera;
    public GameObject TreeBossComing;
    public GameObject TreeBossDieing;
    public GameObject BossBorn,Stone;   
    private void Start()
    {
        TreeBossComing.SetActive(false);
        TreeBossDieing.SetActive(false);
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        StartCoroutine(BossComing());
        BossBorn.gameObject.SetActive(false);
        Stone.SetActive(true);
    }

    public void BossDieAni()
    {
        StartCoroutine(BossDie());
    }
    IEnumerator BossComing()
    {
        yield return new WaitForSeconds(2);
        MusicManager.Instance.PlaySound(40);
        yield return new WaitForSeconds(0.05f);
        TimeLine.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        Camera.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        TreeBossComing.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.ShowClassInfo("不死菩提树", "真灵", "大食王国，在西海中。有一方石，石上多树，干赤叶青，枝上总生小儿，长六七寸，见人皆笑，动其手足，头著树枝。使摘一枝，小儿便死!");
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        yield return new WaitForSeconds(0.05f);
        TimeLine.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        Camera.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        TreeBossComing.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(1);
        yield return new WaitForSeconds(0.05f);
        BossBorn.gameObject.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        PlayerCtrl.Instance.transform.gameObject.GetComponent<NavMeshObstacle>().enabled = false;
    }
    IEnumerator BossDie()
    {
        yield return new WaitForSeconds(0.2f);
        TimeLine.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        Camera.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        TreeBossDieing.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(5);
        yield return new WaitForSeconds(0.05f);
        CameraPlay.WidescreenH_OFF();
        yield return new WaitForSeconds(0.05f);
        TimeLine.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        Camera.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        TreeBossDieing.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(1);
        yield return new WaitForSeconds(0.05f);
        PlayerCtrl.Instance.transform.gameObject.GetComponent<NavMeshObstacle>().enabled = true;
        Stone.SetActive(false);
    }
}
