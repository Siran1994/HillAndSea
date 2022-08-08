using UnityEngine;
using DG.Tweening;

public class Egg : MonoBehaviour
{
    Rigidbody rigidbody;
    public GameObject SmokeEffect,HatchEffect;
    public GameObject HandArea;
    public DOTweenAnimation tweenAnimation;
    public EggHpPanel headHPPanel;
    public string Eggname;
    [HideInInspector]
    public float hp, maxhp;
    private void Start()
    {
        TryGetComponent(out rigidbody);
        rigidbody.useGravity = true;
        headHPPanel.InitData(Eggname);
        maxhp = PlayerTable.Instance.atkValue * 4;
        hp = maxhp;
    }

    private void OnTriggerEnter(Collider other)
    {       
        if (other.name == "Terrain")
        {
            MusicManager.Instance.PlaySound(19);
            VibrationManager.TapVibrateCustom(100);
            CameraPlay.EarthQuakeShake(0.8f, 15, 1.2f);
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
            SmokeEffect.SetActive(true);
        }
    }
}
