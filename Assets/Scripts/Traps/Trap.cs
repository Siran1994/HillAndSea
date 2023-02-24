using UnityEngine;
using DG.Tweening;
using Tangzx.ABSystem;
/*****************************************
文件:   Trap.cs
作者:   Siran
日期:   2021/6/25 16:50:22
功能:   Nothing
*****************************************/
[HelpURL("https://github.com/Siran1994")]
public class Trap : MonoBehaviour
{
    new Rigidbody rigidbody;
    public GameObject SmokeEffect;
    public GameObject HandArea;
    public EggHpPanel headHPPanel;
    [HideInInspector]
    public int count;
    bool isDown = false;   
    private void Start()
    {      
        TryGetComponent(out rigidbody);
        rigidbody.useGravity = true;
        //初始次数
        count = PlayerPrefs.GetInt("DragonFootCount", DataManager.Instance.otherSetting.DragonFootCount);
        Debug.Log("当前次数是: " + count);
        headHPPanel.InitData("龙爪");             
        var go = Instantiate(HandArea);
        go.transform.position = PlayerCtrl.Instance.transform.position;
        go.transform.localScale = Vector3.one * 0.3f;
        go.transform.DOScale(new Vector3(10, 10, 10), 3);
        Destroy(go, 5);          
    }    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isDown == false)
        {          
            MusicManager.Instance.PlaySound(19);
            if (PlayerCtrl.Instance.isDie == false)
            {
                CameraPlay.EarthQuakeShake(1.2f, 20, 2);
                AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>//攻击出血特效
                {
                    go.transform.localPosition = 
                    new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward;
                    go.transform.localRotation = Quaternion.identity;
                });

                PlayerCtrl.Instance.UpdatePlayerHp(999999);
            }
        }
        if (other.name == "Terrain")
        {
            isDown = true;          
            MusicManager.Instance.PlaySound(19);          
            CameraPlay.EarthQuakeShake(1.2f, 20, 2);           
            rigidbody.velocity = Vector3.zero;
            rigidbody.useGravity = false;
            SmokeEffect.SetActive(true);
        }
    }   
}
