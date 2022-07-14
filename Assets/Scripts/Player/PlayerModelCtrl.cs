using UnityEngine;
using cakeslice;
using DG.Tweening;
using StarterAssets;

public class PlayerModelCtrl : MonoBehaviour
{
    public MonsterId monsterId;
    public SphereCollider sphereCollider;

    public Transform AtkPos;  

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
        Messenger.AddListener("DoMove", delegate 
        {
            isFocusEnemy = false;
            chaseTarget = null;
        });
    }
    float ffTimeer, ffTimerTotal;   

    public void FrameFrozen(float time)
    {
        ffTimeer = time;
        ffTimerTotal = time;
    }
    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(AtkPos.position, PlayerTable.Instance.AtkRadius);
    }

    public void SpeedChangeAni(float interval)
    {
        if (UICanvasControllerInput.isRun)
        {
            PlayerCtrl.Instance.RunSpeed = 0;

            DOTween.To(() => PlayerCtrl.Instance.RunSpeed, x => PlayerCtrl.Instance.RunSpeed = x, 5, interval*2f)
                .OnComplete(delegate
                {
                    PlayerCtrl.Instance.RunSpeed = 5;
                });
        }
        else
        {
            PlayerCtrl.Instance.MoveSpeed = 0;

            DOTween.To(() => PlayerCtrl.Instance.MoveSpeed, x => PlayerCtrl.Instance.MoveSpeed = x, 3, interval)
                .OnComplete(delegate
                {
                    PlayerCtrl.Instance.MoveSpeed = 3;
                });
        }
    }

    BossAI CurrentBoss = null;
    public void AttackEvent()//玩家开始攻击
    {
       

      //  if (PlayerTable.Instance.monsterId== monsterId)
        {          
            Debug.Log("玩家开始攻击");            
            if (isCanEat)
                return;

            Collider[] colliders = Physics.OverlapSphere(AtkPos.position, PlayerTable.Instance.AtkRadius, 1 << LayerMask.NameToLayer("Enemy"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;

                PlaySound(audioClips[Random.Range(0, 3)]);
                SpeedChangeAni(1.5f);
                VibrationManager.TapVibrateCustom(100);

                FrameFrozen(1f);

                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                    AtkPos.position+new Vector3(0,-1,0),
                    Quaternion.identity);

                if (colliders[0].transform.CompareTag("Enemy"))
                {
                    chaseTarget = colliders[0].gameObject;
                    isFocusEnemy = true;
                    var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                    var damage = (PlayerTable.Instance.atkValue - CurrentEnemy.currentEnemyInfo.def) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    CurrentEnemy.UpdateEnemyHp(damage);
                    CameraCtrl.Instance.PlayCameraShake();
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    {
                        Debug.Log("敌人死亡");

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
                        var damage = (PlayerTable.Instance.atkValue - CurrentBoss.currentEnemyInfo.def) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                        if (CurrentBoss.currentEnemyInfo.hp <= 0)
                            return;
                        CurrentBoss.UpdateEnemyHp(damage);
                        CameraCtrl.Instance.PlayCameraShake();
                        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentBoss.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                        Messenger.Broadcast("ShowEnemyInfo", CurrentBoss.currentEnemyInfo, true);
                        if (CurrentBoss.currentEnemyInfo.hp <= 0)
                        {
                            Debug.Log("Boss死亡");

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
    public void AttackOverEvent()//玩家攻击结束
    {
      //  if (PlayerTable.Instance.monsterId == monsterId)
        {           
            Debug.Log("攻击结束");
            isFocusEnemy = false;
            chaseTarget = null;          
            if (isCanEat&& isStartToEat)
            {
                Collider[] colliders = Physics.OverlapSphere(AtkPos.position, PlayerTable.Instance.AtkRadius + 1, 1 << LayerMask.NameToLayer("EnemyDie"));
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
                                       case EnemyType.巨蝎:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                           {
                                               PlayerCtrl.Instance.ShowMissonTips("成功击败巨蝎!!!");
                                           });
                                           break;
                                       case EnemyType.血猿:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                           {
                                               PlayerCtrl.Instance.ShowMissonTips("成功击败血猿!!!");
                                           });
                                           break;
                                       case EnemyType.火龙:
                                           TimeManager.DelayCallBack(2.5f, delegate
                                            {
                                                PlayerCtrl.Instance.ShowMissonTips("成功击败最终Boss!!!");
                                                TimeManager.DelayCallBack(1f, delegate
                                                {
                                                    MusicManager.Instance.PlayMusic(2, 0);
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
        if (ffTimeer > 0)
        {
            ffTimeer -= Time.deltaTime;
            Time.timeScale = Mathf.Lerp(0.5f, 1f, (1 - (ffTimeer / ffTimerTotal)));
        }
    }
    private void FocusPlayer()
    {
        if (chaseTarget != null)
        {
            Quaternion landRotation = Quaternion.LookRotation(chaseTarget.transform.position - transform.position, Vector3.up);
            PlayerCtrl.Instance.transform.rotation = Quaternion.Slerp(
                PlayerCtrl.Instance.transform.rotation,
                Quaternion.Euler(0, landRotation.eulerAngles.y,0),
                Time.deltaTime * 2.5f);            
        }
    }
    public void HurtAnimEvent()//玩家开始受击
    {
        PlaySound(audioClips[Random.Range(0, 3)]);
        VibrationManager.TapVibrateCustom(100);
        SpeedChangeAni(1.5f);
    }

    public void HurtAnimOverEvent()//玩家受击结束
    {       
    }
    public void PlayRunSound()
    {
        //Debug.Log("播放跑步声音");
        PlaySound(run);
    }   

    public bool isCanEat = false;
    EnemyAi tmpEnemyAi = null;
    BossAI tmpBossAI = null;
    private void OnTriggerEnter(Collider other)
    {
       // if (PlayerTable.Instance.monsterId == monsterId)
        {
            if (other.gameObject.layer== LayerMask.NameToLayer("EnemyDie"))
            {
                if (other.gameObject.CompareTag("Enemy"))
                {
                    Debug.Log("检测到死亡敌人,可以吞噬");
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
                    Debug.Log("检测到死亡敌人,可以吞噬");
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
       // if (PlayerTable.Instance.monsterId == monsterId)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("EnemyDie"))
            {
                Debug.Log("没有检测到死亡敌人,不可以吞噬");
                PlayerCtrl.Instance.outlineEffect.enabled = false;
                isCanEat = false;
                Messenger.Broadcast("CanEat", isCanEat);
            }
        }
    }

    public AudioSource audioSource;
    public AudioClip die,run;

    public AudioClip[] audioClips;

    public void PlaySound(AudioClip clip)
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (clip != null && audioSource != null)
        {
            if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
                audioSource.volume = OtherSetting.Instance.SoundVolume;
            else
                audioSource.volume = 0;
            if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
                return;
            audioSource.PlayOneShot(clip);
        }
    }
}
