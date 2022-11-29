using UnityEngine;
public class FlyToPlayer : MonoBehaviour
{    
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position,
            PlayerCtrl.Instance.PlayerModel.transform.position + Vector3.up * 2f, 20 * Time.deltaTime);
      
        if (Vector3.Distance(transform.position, PlayerCtrl.Instance.PlayerModel.transform.position) <= 2f)
            Messenger.Broadcast("PlayDisAppear");
    }
}
