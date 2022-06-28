using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using cakeslice;

public class PlayerModelCtrl : MonoBehaviour
{
    public PlayerType playerType;  

    private void Start()
    {
        Messenger.AddListener("StartToEat", (bool isTrue) =>
        {
            isStartToEat = isTrue;
        });
    }

    public void AttackEvent()
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType== playerType)
        {
            //Debug.Log("ÕÊº“π•ª˜");
            //  SoundManager.instance.PlaySound(SoundName.atk_fist, 1);
            if (isCanEat)
                return;

            Collider[] colliders = Physics.OverlapSphere(new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z), 2, 1 << LayerMask.NameToLayer("Enemy"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                    new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward * 2,
                    Quaternion.identity);

                var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                var damage = (PlayerCtrl.Instance.currentPlayerData.atkValue - CurrentEnemy.currentEnemyInfo.def) * 1 * Random.Range(0.85f, 1.15f);
                if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    return;
                CurrentEnemy.UpdateEnemyHp(damage);
                CameraCtrl.Instance.PlayCameraShake();
                PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.red, 4, 20f, -1f, 2.2f, bl_Guidance.RightDown);
                Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                {
                    Debug.Log("µ–»ÀÀ¿Õˆ");
                   
                    CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                }
            }
        }
        
    }

    bool isStartToEat = false;
    public void AttackOverEvent()
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType == playerType)
        {
            //Debug.Log("π•ª˜Ω· ¯");
            if(isCanEat&& isStartToEat)
            {
                Collider[] colliders = Physics.OverlapSphere(new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z), 2, 1 << LayerMask.NameToLayer("EnemyDie"));
                if (colliders.Length > 0)
                {
                    if (!colliders[0].gameObject.activeInHierarchy)
                        return;
                    var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();                 
                   
                    PlayerCtrl.Instance.outlineEffect.enabled = false;
                    Messenger.Broadcast("UpdatePlayerExp", CurrentEnemy.currentEnemyInfo.exp);                  
                    Destroy(colliders[0].gameObject);
                    isCanEat = false;                   
                    isStartToEat = false;
                }
            }
        }
            
    }

    public void PlayRunSound()
    {
        //Debug.Log("≤•∑≈≈‹≤Ω…˘“Ù");
        //SoundManager.instance.PlaySound(SoundName.run, 0.3f);
    }

    public bool isCanEat = false;
    EnemyAi tmpEnemyAi = null;

    private void OnTriggerEnter(Collider other)
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType == playerType)
        {
            if (other.gameObject.layer== LayerMask.NameToLayer("EnemyDie"))
            {
                Debug.Log("ºÏ≤‚µΩÀ¿Õˆµ–»À,ø…“‘ÕÃ …");
                isCanEat = true;
                tmpEnemyAi = other.gameObject.GetComponent<EnemyAi>();
                tmpEnemyAi.OutLineNode.AddComponent<cakeslice.Outline>();
                PlayerCtrl.Instance.outlineEffect.enabled = true;
                Messenger.Broadcast("CanEat",isCanEat);              
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType == playerType)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("EnemyDie"))
            {
                Debug.Log("√ª”–ºÏ≤‚µΩÀ¿Õˆµ–»À,≤ªø…“‘ÕÃ …");
                PlayerCtrl.Instance.outlineEffect.enabled = false;
                isCanEat = false;
                Messenger.Broadcast("CanEat", isCanEat);
            }
        }
    }
}
