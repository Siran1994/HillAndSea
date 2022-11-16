using UnityEngine;

public class TransDoor : MonoBehaviour
{
    public TransDoorManager doorManager;
    public GameObject TransEffect;
    BoxCollider boxCollider;   
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var TargetTrans = doorManager.TransDoors[Random.Range(0, doorManager.TransDoors.Length)];
            boxCollider = TargetTrans.GetComponentInChildren<BoxCollider>();
            boxCollider.enabled = false;
            TransEffect.SetActive(true);
            TimeManager.DelayCallBack(1.5f, delegate
             {
                 SceneCtrl.Instance.Player.SetPositionAndRotation(TargetTrans.position + Vector3.up * 2f, Quaternion.identity);
                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                 GDModeUi.Instance.ShowTips("<color=red>10s</color>可再次使用传送门!");
                 TimeManager.DelayCallBack(10, delegate 
                 {
                     boxCollider.enabled = true;
                     TransEffect.SetActive(false);
                 });
             });            
        }
    }
}
