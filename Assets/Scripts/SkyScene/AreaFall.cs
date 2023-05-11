using UnityEngine;

public class AreaFall : MonoBehaviour
{   
    public Transform RestartPos;    
 
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCtrl.Instance._controller.enabled = false;
            PlayerCtrl.Instance.canMove = false;
            PlayerCtrl.Instance.transform.parent.position = RestartPos.position;
            PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
            PlayerCtrl.Instance.transform.localRotation = RestartPos.localRotation;
            PlayerCtrl.Instance._controller.enabled = true;
            PlayerCtrl.Instance.canMove = true;

            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                    new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                    Quaternion.identity);
            int damage = LevelMgr.Instance.playerTable.maxHp / 3;

            PlayerCtrl.Instance.UpdatePlayerHp(damage);
        }
    }   
}
