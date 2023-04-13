using System.Collections;
using UnityEngine;

public class SkyTransDoor : MonoBehaviour
{
    public GameObject TransEffect;
    public GameObject FinishEffect;
    public Transform FinalPos;
    public SphereCollider collider;
    public bool isSkyTransDoor = true;
    void Start()
    {
        if (isSkyTransDoor)
        {
            transform.parent.gameObject.SetActive(false);
        }       
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {           
            TransEffect.SetActive(true);
            MusicManager.Instance.PlaySound(33);
            TimeManager.Instance.DelayCallBack(1.5f, delegate
            {
                PlayerCtrl.Instance.transform.parent.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                PlayerCtrl.Instance.transform.localRotation = FinalPos.localRotation;
                CameraCtrl.Instance._cinemachineTargetYaw = 0;
                FinishEffect.SetActive(true);
                TimeManager.Instance.DelayCallBack(1.5f, delegate
                {
                    TransEffect.SetActive(false);
                    FinishEffect.SetActive(false);
                    if (isSkyTransDoor)
                    {
                        transform.parent.gameObject.SetActive(false);
                    }
                    else
                    {
                        TipManager.Instance.ShowMissonTips("10s后可再次使用传送功能!");
                        StartCoroutine(CanTransAgain());
                    }
                });                
            });
        }
    }
    IEnumerator CanTransAgain()
    {
        if (collider)
            collider.enabled = false;
        yield return new WaitForSeconds(10);
        if (collider)
            collider.enabled = true;
    }
}
