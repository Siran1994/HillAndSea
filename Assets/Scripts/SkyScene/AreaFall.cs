using Tangzx.ABSystem;
using UnityEngine;

public class AreaFall : MonoBehaviour
{
    public Transform RestartPos;
  
    public static string AreaName = "";
         
    private void Start()
    {
        Messenger.AddListener("PlayerFall", delegate
         {
             if (transform.name == AreaName)
             {
                 SceneCtrl.Instance.Player.position = RestartPos.position;
                 SceneCtrl.Instance.SunNode.localPosition = Vector3.zero;
                 SceneCtrl.Instance.SunNode.localRotation = RestartPos.localRotation;
                 SceneCtrl.Instance.characterController.enabled = true;
                 PlayerCtrl.Instance.canMove = true;             

                 AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>//¹¥»÷³öÑªÌØÐ§
                 {
                     go.transform.localPosition = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward;
                     go.transform.localRotation = Quaternion.identity;
                 });

                 int damage = DataManager.Instance.playerTable.maxHp / 3;

                 PlayerCtrl.Instance.UpdatePlayerHp(damage);
             }
         });
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        { 
            AreaName = transform.name;            
        }
    }   
}
