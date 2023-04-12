using UnityEngine;

public class SkyTransDoor : MonoBehaviour
{
    public GameObject TransEffect;
    public GameObject FinishEffect;
    public Transform FinalPos;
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
                FinishEffect.SetActive(true);
                TimeManager.Instance.DelayCallBack(1.5f, delegate
                {
                    TransEffect.SetActive(false);
                    FinishEffect.SetActive(false);
                    if (isSkyTransDoor)
                    {
                        transform.parent.gameObject.SetActive(false);
                    }
                });                
            });
        }
    }
}
