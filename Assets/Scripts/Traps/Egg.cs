using UnityEngine;

public class Egg : MonoBehaviour
{
    Rigidbody rigidbody;
    public GameObject SmokeEffect;
    public GameObject HandArea;

    private void Start()
    {
        TryGetComponent(out rigidbody);
        rigidbody.useGravity = true;         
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
