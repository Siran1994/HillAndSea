using System.Collections;
using UnityEngine;

public class SkyComing : MonoBehaviour
{
    //Boss刷新
    public GameObject BossBorn;
    public GameObject BossCG;
    public Camera camera;
    public Transform FinalPos;

    private void Start()
    {      
        BossCG.SetActive(false);
        BossBorn.SetActive(false);
        if (BossBorn.transform.childCount > 0)
        {
            BossBorn.SetActive(false);
            BossBorn.GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
            Destroy(BossBorn.transform.GetChild(0).gameObject);
        }
        if (LevelMgr.Instance.playerTable.lv > 60)
        {
            StartCoroutine(SkyHitComing());
        }
        Messenger.AddListener("SkyHitComing", delegate
         {
             SkyBossComing();
         });
        TimeManager.Instance.DelayCallBack(3, delegate
         {
             TipManager.Instance.ShowMissonTips("魔兵刑天将在7分钟后降临战场!");
         });
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SkyBossComing();
        }
    }

    IEnumerator SkyHitComing()
    {
        yield return new WaitForSeconds(420);
        SkyBossComing();
    }

    void SkyBossComing()
    {
        TimeManager.Instance.DelayCallBack(3, delegate
        {
            StartCoroutine(BossComing());
            TimeManager.Instance.DelayCallBack(5, delegate
            {
                TipManager.Instance.ShowClassInfo("刑天", "真灵", "刑天与帝至此争神，帝断其首，葬之常羊之山。乃以乳为目，以脐为口，操干戚以舞");
            });
        });
    }
    IEnumerator BossComing()
    {
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.audioSource[0].volume = 0;
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(0.05f);
        BossCG.SetActive(true);//刑天出场
        yield return new WaitForSeconds(6);
        PlayerCtrl.Instance.transform.parent.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;       
        yield return new WaitForSeconds(2);
        CameraPlay.WidescreenH_OFF();
        yield return new WaitForSeconds(0.05f);
        BossCG.SetActive(false);//刑天退场
        yield return new WaitForSeconds(0.05f);
        BossBorn.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(1);
        MusicManager.Instance.audioSource[0].volume = 0.7f;
        PlayerCtrl.Instance.isGod = false;
    }
}