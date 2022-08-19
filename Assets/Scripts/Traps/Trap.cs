using UnityEngine;
using DG.Tweening;
/*****************************************
	 文件:   Trap.cs
	 作者:   Siran
	 日期:   2021/6/25 16:50:22
	 功能:   Nothing
 *****************************************/
 [HelpURL("https://github.com/Siran1994")]
public class Trap : MonoBehaviour
{  
    Rigidbody rigidbody;
    public GameObject SmokeEffect;
    public GameObject HandArea;
    public EggHpPanel headHPPanel;
    [HideInInspector]
    public float hp, maxhp;
    bool isDown = false;
    bool isIn = false;
    private void Start()
    {      
        TryGetComponent(out rigidbody);
        rigidbody.useGravity = true;
        headHPPanel.InitData("龙爪");
        maxhp = 999999;
        hp = maxhp;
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
                VibrationManager.TapVibrateCustom(100);
                CameraPlay.EarthQuakeShake(1.2f, 20, 2);
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
              new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
              Quaternion.identity);
                PlayerCtrl.Instance.UpdatePlayerHp(999999);
            }
        }
        if (other.name == "Terrain")
        {
            isDown = true;          
            MusicManager.Instance.PlaySound(19);
            VibrationManager.TapVibrateCustom(100);
            CameraPlay.EarthQuakeShake(1.2f, 20, 2);
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
            SmokeEffect.SetActive(true);
        }
    }   
}
