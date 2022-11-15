using UnityEngine;

public class TransDoor : MonoBehaviour
{
    public TransDoorManager doorManager;
    BoxCollider boxCollider;   
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var TargetTrans = doorManager.TransDoors[Random.Range(0, doorManager.TransDoors.Length)];
            boxCollider = TargetTrans.GetComponent<BoxCollider>();
            boxCollider.enabled = false;
            SceneCtrl.Instance.Player.SetPositionAndRotation(TargetTrans.position + Vector3.up * 2f, Quaternion.identity);
            TimeManager.DelayCallBack(1f, delegate
            {
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                GDModeUi.Instance.ShowTips("10s可再次使用传送门!");
                TimeManager.DelayCallBack(10, delegate { boxCollider.enabled = true; });
            });
        }
    }
}
