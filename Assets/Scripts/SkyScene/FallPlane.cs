using UnityEngine;

public class FallPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Íæ¼ÒµôÂä!!!!");
            SceneCtrl.Instance.characterController.enabled = false;           
            PlayerCtrl.Instance.canMove = false;
            Messenger.Broadcast("PlayerFall");
        }
    }
}
