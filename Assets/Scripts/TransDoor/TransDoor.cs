using UnityEngine;

public class TransDoor : MonoBehaviour
{
    public TransDoorManager doorManager;
    public GameObject TransEffect;
    public GameObject FinishEffect;
    BoxCollider boxCollider;   
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var TargetTrans = doorManager.TransDoors[Random.Range(0, doorManager.TransDoors.Length)];
            boxCollider = TargetTrans.GetComponentInChildren<BoxCollider>();
            boxCollider.enabled = false;
            TransEffect.SetActive(true);
            MusicManager.Instance.PlaySound(33);
            TimeManager.Instance.DelayCallBack(1.5f, delegate
             {
                 PlayerCtrl.Instance.transform.parent.SetPositionAndRotation(TargetTrans.position + Vector3.up * 2f, Quaternion.identity);
                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                 TimeManager.Instance.DelayCallBack(.5f, delegate
                  {
                      TargetTrans.GetComponentInChildren<TransDoor>().FinishEffect.SetActive(true);
                  });
                 TipManager.Instance.ShowMissonTips("<color=red>10s</color>可再次使用传送门!");
                 TimeManager.Instance.DelayCallBack(10, delegate 
                 {
                     boxCollider.enabled = true;
                     TransEffect.SetActive(false);
                     TargetTrans.GetComponentInChildren<TransDoor>().FinishEffect.SetActive(false);
                 });
             });            
        }
    }
}
