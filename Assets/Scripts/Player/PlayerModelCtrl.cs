using UnityEngine;
using cakeslice;

public class PlayerModelCtrl : MonoBehaviour
{
    public PlayerType playerType;
    public SphereCollider sphereCollider;

    public Transform AtkPos;
    public float AtkRadius = 2f;

    private void Start()
    {
        TryGetComponent(out sphereCollider);
        sphereCollider.enabled = false;
        Messenger.AddListener("StartToEat", (bool isTrue) =>
        {
            isStartToEat = isTrue;
        });

        Messenger.AddListener("FindBoss", (BossAI bossAI) =>
        {
            CurrentBoss = bossAI;
        });
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(AtkPos.position, AtkRadius);
    }

    BossAI CurrentBoss = null;
    public void AttackEvent()
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType== playerType)
        {
            PlayerCtrl.Instance.canMove = false;
            Debug.Log("ÕÊº“ø™ ºπ•ª˜");
            //  SoundManager.instance.PlaySound(SoundName.atk_fist, 1);
            if (isCanEat)
                return;

            Collider[] colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius, 1 << LayerMask.NameToLayer("Enemy"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;               
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                    new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward * 2,
                    Quaternion.identity);

                if (colliders[0].transform.CompareTag("Enemy"))
                {
                    chaseTarget = colliders[0].gameObject;
                    isFocusEnemy = true;
                    var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                    var damage = (PlayerCtrl.Instance.currentPlayerData.atkValue - CurrentEnemy.currentEnemyInfo.def) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    CurrentEnemy.UpdateEnemyHp(damage);
                    CameraCtrl.Instance.PlayCameraShake();
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    {
                        Debug.Log("µ–»ÀÀ¿Õˆ");

                        CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                        TimeManager.DelayCallBack(1f, delegate
                        {
                            sphereCollider.enabled = true;
                        });
                    }
                }

                for (int i = 0; i < colliders.Length; i++)
                {                   
                    if (colliders[i].transform.CompareTag("Boss"))
                    {                     
                        var damage = (PlayerCtrl.Instance.currentPlayerData.atkValue - CurrentBoss.currentEnemyInfo.def) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                        if (CurrentBoss.currentEnemyInfo.hp <= 0)
                            return;
                        CurrentBoss.UpdateEnemyHp(damage);
                        CameraCtrl.Instance.PlayCameraShake();
                        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentBoss.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                        Messenger.Broadcast("ShowEnemyInfo", CurrentBoss.currentEnemyInfo, true);
                        if (CurrentBoss.currentEnemyInfo.hp <= 0)
                        {
                            Debug.Log("BossÀ¿Õˆ");

                            CurrentBoss.gameObject.layer = LayerMask.NameToLayer("EnemyDie");

                            TimeManager.DelayCallBack(1f, delegate
                            {
                                sphereCollider.enabled = true;
                            });
                        }
                        return;
                    }
                }             
            }
        }        
    }

    bool isStartToEat = false;
    public void AttackOverEvent()
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType == playerType)
        {
            PlayerCtrl.Instance.canMove = true;
            Debug.Log("π•ª˜Ω· ¯");
            isFocusEnemy = false;
            chaseTarget = null;          
            if (isCanEat&& isStartToEat)
            {
                Collider[] colliders = Physics.OverlapSphere(AtkPos.position, 3, 1 << LayerMask.NameToLayer("EnemyDie"));
                if (colliders.Length > 0)
                {
                    if (!colliders[0].gameObject.activeInHierarchy)
                        return;

                    if (colliders[0].transform.CompareTag("Enemy"))
                    {
                        var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();

                        colliders[0].transform.GetComponent<Dissolve>().DoFade(
                            delegate
                            {
                                PlayerCtrl.Instance.outlineEffect.enabled = false;

                            }, delegate
                            {

                            }, delegate
                            {
                                Destroy(colliders[0].gameObject);
                                sphereCollider.enabled = false;
                                TimeManager.DelayCallBack(2f, delegate
                                {
                                    PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                                });                              
                            });                                              

                        TimeManager.DelayCallBack(1f, delegate
                         {
                             PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                             Messenger.Broadcast("UpdatePlayerExp", CurrentEnemy.currentEnemyInfo.exp);
                         });                      

                        isCanEat = false;
                        isStartToEat = false;
                    }

                    if (colliders[0].transform.CompareTag("Boss"))
                    {
                        var CurrentEnemy = colliders[0].transform.GetComponent<BossAI>();

                        colliders[0].transform.GetComponent<Dissolve>().DoFade(
                           delegate
                           {
                               PlayerCtrl.Instance.outlineEffect.enabled = false;

                           }, delegate
                           {

                           }, delegate
                           {
                               Destroy(colliders[0].gameObject);
                               sphereCollider.enabled = false;

                               TimeManager.DelayCallBack(2f, delegate 
                               {
                                   PlayerCtrl.Instance.ExperienceEffect.SetActive(false);

                                   switch (CurrentEnemy.enemyType)
                                   {
                                       case EnemyType.æﬁ–´:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                           {
                                               PlayerCtrl.Instance.ShowMissonTips("≥…π¶ª˜∞‹æﬁ–´!!!");
                                           });
                                           break;
                                       case EnemyType.—™‘≥:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                           {
                                               PlayerCtrl.Instance.ShowMissonTips("≥…π¶ª˜∞‹—™‘≥!!!");
                                           });
                                           break;
                                       case EnemyType.ª¡˙:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                            {
                                                PlayerCtrl.Instance.ShowMissonTips("≥…π¶ª˜∞‹◊Ó÷’Boss!!!");
                                                TimeManager.DelayCallBack(1f, delegate 
                                                {
                                                    GameManager.Instance.WinPanel.SetActive(true);
                                                });
                                            });                                                                               
                                           break;
                                   }
                               });                               
                           });

                        TimeManager.DelayCallBack(1f, delegate
                         {
                             PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                             Messenger.Broadcast("UpdatePlayerExp", CurrentEnemy.currentEnemyInfo.exp);
                         });                     

                        isCanEat = false;
                        isStartToEat = false;
                    }
                }
            }
        }            
    }

    GameObject chaseTarget = null;
    bool isFocusEnemy = false;
    private void FixedUpdate()
    {
        if (isFocusEnemy)
            FocusPlayer();
    }
    private void FocusPlayer()
    {
        if (chaseTarget != null)
        {
            Quaternion landRotation = Quaternion.LookRotation(chaseTarget.transform.position - transform.position, Vector3.up);
            PlayerCtrl.Instance.transform.rotation = Quaternion.Slerp(
                PlayerCtrl.Instance.transform.rotation,
                Quaternion.Euler(0, landRotation.eulerAngles.y,0),
                Time.deltaTime * 5f);            
        }
    }
    public void HurtAnimEvent()
    {
        PlayerCtrl.Instance.canMove = false;
    }

    public void HurtAnimOverEvent()
    {
        PlayerCtrl.Instance.canMove = true;
    }
    public void PlayRunSound()
    {
        //Debug.Log("≤•∑≈≈‹≤Ω…˘“Ù");
        //SoundManager.instance.PlaySound(SoundName.run, 0.3f);
    }   

    public bool isCanEat = false;
    EnemyAi tmpEnemyAi = null;
    BossAI tmpBossAI = null;
    private void OnTriggerEnter(Collider other)
    {
        if (PlayerCtrl.Instance.currentPlayerData.playerType == playerType)
        {
            if (other.gameObject.layer== LayerMask.NameToLayer("EnemyDie"))
            {
                if (other.gameObject.CompareTag("Enemy"))
                {
                    Debug.Log("ºÏ≤‚µΩÀ¿Õˆµ–»À,ø…“‘ÕÃ …");
                    isCanEat = true;
                    tmpEnemyAi = other.gameObject.GetComponent<EnemyAi>();

                    if (tmpEnemyAi.OutLineNode.GetComponent<cakeslice.Outline>() == null)
                    {
                        tmpEnemyAi.OutLineNode.AddComponent<cakeslice.Outline>();
                    }
                    PlayerCtrl.Instance.outlineEffect.enabled = true;
                    Messenger.Broadcast("CanEat", isCanEat);
                }
                if (other.gameObject.CompareTag("Boss"))
                {
                    Debug.Log("ºÏ≤‚µΩÀ¿Õˆµ–»À,ø…“‘ÕÃ …");
                    isCanEat = true;
                    tmpBossAI = other.gameObject.GetComponent<BossAI>();

                    if (tmpBossAI.OutLineNode.GetComponent<cakeslice.Outline>() == null)
                    {
                        tmpBossAI.OutLineNode.AddComponent<cakeslice.Outline>();
                    }
                    PlayerCtrl.Instance.outlineEffect.enabled = true;
                    Messenger.Broadcast("CanEat", isCanEat);
                }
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


//    Shader shader = Shader.Find("Custom/Dissolve");
//    var EnemyMaterial = CurrentEnemy.OutLineNode.GetComponent<SkinnedMeshRenderer>().sharedMaterial;
//    EnemyMaterial.shader = shader;
//                        float v = 3;
//    DOTween.To(() => v, x => v = x, 0, 3f)
//                            .OnStart(delegate
//                            {
//                                PlayerCtrl.Instance.outlineEffect.enabled = false;
//                            })
//                            .OnUpdate(delegate
//                            {
//                                EnemyMaterial.SetFloat("_Dissolve", v);
//                            })
//                            .OnComplete(delegate
//                            {
//                                Destroy(colliders[0].gameObject);
//sphereCollider.enabled = false;
//                                Observable.Timer(TimeSpan.FromSeconds(2f))
//                                .Subscribe(delegate
//                                {
//                                    PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
//                                });
//                            });
}
