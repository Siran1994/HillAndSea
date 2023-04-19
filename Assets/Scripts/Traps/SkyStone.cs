using UnityEngine;

public class SkyStone : MonoBehaviour
{  
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MusicManager.Instance.PlaySound(19);
            if (PlayerCtrl.Instance.isDie == false)
            {
                CameraPlay.EarthQuakeShake(1.2f, 20, 2);
                GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward, Quaternion.identity);
                PlayerCtrl.Instance.UpdatePlayerHp(10000);
                if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                    DataManager.Instance.buffTable.SetBuff(BuffType.ÉÕ×Æ, other.GetComponentInChildren<PlayerModelCtrl>());
            }
        }
        if (other.name == "Terrain")
        {           
            MusicManager.Instance.PlaySound(19);
            CameraPlay.EarthQuakeShake(1.2f, 20, 2);           
        }
    }
}
