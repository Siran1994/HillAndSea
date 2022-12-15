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

                 GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                         new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                         Quaternion.identity);
                 float damage = PlayerTable.Instance.maxHp / 3;

                 PlayerCtrl.Instance.UpdatePlayerHp(damage);
             }
         });
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {           
            Debug.Log("当前所属区域" + transform.name);
            AreaName = transform.name;            
        }
    }   
}
