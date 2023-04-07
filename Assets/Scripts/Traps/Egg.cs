using UnityEngine;
using DG.Tweening;

public class Egg : MonoBehaviour
{
    new Rigidbody rigidbody;
    public GameObject SmokeEffect,HatchEffect;
    public GameObject HandArea;   
    public EggHpPanel headHPPanel;  
    [HideInInspector]
    public int count;
    [HideInInspector]
    public Animator animator;
    private void Start()
    {
        TryGetComponent(out rigidbody);       
        rigidbody.useGravity = true;
        if (headHPPanel)
        {
            headHPPanel.InitData(gameObject.name);
            //³õÊ¼´ÎÊý
            count = DataManager.Instance.otherSetting.EggMaxCount;
        }
    }  
    private void OnTriggerEnter(Collider other)
    {       
        if (other.name == "Terrain")
        {
            MusicManager.Instance.PlaySound(19);
            if (animator == null)
                CameraPlay.EarthQuakeShake(0.8f, 15, 1.2f);
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
            if (SmokeEffect)
                SmokeEffect.SetActive(true);           
        }
    }
    public Tweener PlayShakeAni()
    {
        return transform.DOShakeScale(1, 1, 15, 60).SetEase(Ease.InOutSine);
    }
}
