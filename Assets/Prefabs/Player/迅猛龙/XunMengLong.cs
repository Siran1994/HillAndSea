using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XunMengLong : MonoBehaviour
{
    public void AttackEvent()
    {       
        //Debug.Log("Íæ¼Ò¹¥»÷");
        //  SoundManager.instance.PlaySound(SoundName.atk_fist, 1);
        Collider[] colliders = Physics.OverlapSphere(new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z), 2, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
            var damage = (PlayerCtrl.Instance.currentPlayerData.atkValue - CurrentEnemy.currentEnemyInfo.def) * 1 * Random.Range(0.85f, 1.15f);
            CurrentEnemy.UpdateEnemyHp(damage);
            PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.red, 8, 20f, -1f, 2.2f, bl_Guidance.RightDown);
            Messenger.Broadcast("ShowEnemyInfo",CurrentEnemy.currentEnemyInfo);
            if (CurrentEnemy.currentEnemyInfo.hp<=0)
            {
                Debug.Log("µÐÈËËÀÍö");
                Messenger.Broadcast("CanEat");
            }
        }
    }
    public void AttackOverEvent()
    {
        //Debug.Log("¹¥»÷½áÊø");
    }

    public void PlayRunSound()
    {
        //Debug.Log("²¥·ÅÅÜ²½ÉùÒô");
        //SoundManager.instance.PlaySound(SoundName.run, 0.3f);
    }
}
