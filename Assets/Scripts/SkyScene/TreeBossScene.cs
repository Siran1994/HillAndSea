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
    public GameObject BossBorn;    
    private void Start()
    {
        TreeBossComing.SetActive(false);
        TreeBossDieing.SetActive(false);
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        StartCoroutine(BossComing());
        BossBorn.gameObject.SetActive(false);
        Messenger.AddListener("BossDie", delegate
         {
             StartCoroutine(BossDie());
         });       
       
    }   
    IEnumerator BossComing()
    {
        yield return new WaitForSeconds(2);
        MusicManager.Instance.PlaySound(40);
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossComing.SetActive(true);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        TipManager.Instance.SetCanvasAlpha(0);
        TipManager.Instance.ShowClassInfo("不死菩提树", "真灵", "大食王国，在西海中。有一方石，石上多树，干赤叶青，枝上总生小儿，长六七寸，见人皆笑，动其手足，头著树枝。使摘一枝，小儿便死!");
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossComing.gameObject.SetActive(false);
        TipManager.Instance.SetCanvasAlpha(1);
        BossBorn.gameObject.SetActive(true);
        PlayerCtrl.Instance.transform.gameObject.GetComponent<NavMeshObstacle>().enabled = false;
    }
    IEnumerator BossDie()
    {
        TimeLine.SetActive(true);
        Camera.SetActive(true);
        TreeBossDieing.SetActive(true);
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        TipManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(5);
        CameraPlay.WidescreenH_OFF();
        TimeLine.SetActive(false);
        Camera.SetActive(false);
        TreeBossDieing.gameObject.SetActive(false);
        TipManager.Instance.SetCanvasAlpha(1);
        PlayerCtrl.Instance.transform.gameObject.GetComponent<NavMeshObstacle>().enabled = true;
    }
}
