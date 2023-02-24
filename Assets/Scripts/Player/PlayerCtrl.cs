using cakeslice;
using StarterAssets;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using Tangzx.ABSystem;
using System.Collections;

public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;  
    [Header("奔跑")]
    public float RunSpeed;
    [Header("旋转速度")]
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;  
    [HideInInspector]
    public Transform ModelNode;
    [HideInInspector]
    public SkinnedMeshRenderer meshRenderer;
    [HideInInspector]
    public Animator _animator;
    [HideInInspector]
    public GameObject PlayerModel;
    [HideInInspector]
    public GameObject HealthLoopEffect;
    [HideInInspector]
    public GameObject ExperienceEffect;
    [HideInInspector]
    public GameObject RunEffect;
    [HideInInspector]
    public GameObject _mainCamera;
    [HideInInspector]
    public OutlineEffect outlineEffect;
    [HideInInspector]
    public CharacterController _controller;
    [HideInInspector]
    public StarterAssetsInputs _input;
    [HideInInspector]
    public PlayerModelCtrl _playerModelCtrl;
    //重力
    public float Gravity = -3.5f;
    public bool Grounded = true;
    public float GroundedOffset = -0.14f;
    public float GroundedRadius = 0.28f;
    public LayerMask GroundLayers;
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;
    public float JumpTimeout = 0.50f;
    public float FallTimeout = 0.15f;
    // player
    [Header("加减速")]
    public float SpeedChangeRate = 100.0f;
    public float _speed;
    private float _animationBlend;
    private float _targetRotation = 0.0f;
    private float _rotationVelocity;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;
    public bool canMove = true;
    public bool isDie = false;
    public bool isGod = false;   
    void Awake()
    {
        Instance = this;      
    }    
    void Start()
    {
        StartCoroutine(Init());              
    }

    IEnumerator Init()
    {
        InitInfo();//根据玩家的选择  
        yield return new WaitForSeconds(0.02f);       
        ChangeSkill();
        yield return new WaitForSeconds(0.02f);
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {
                PlayerModel.transform.localScale = Vector3.one * DataManager.Instance.playerTable.GetMonsterData(DataManager.Instance.playerTable.stateType, DataManager.Instance.playerTable.monsterId).originalScale;
                RunSpeed = DataManager.Instance.gDModeData.runSpeed;
                transform.localScale = Vector3.one * DataManager.Instance.playerTable.gdModeScale * 0.45f;
            }
            else
            {
                PlayerModel.transform.localScale = Vector3.one * DataManager.Instance.playerTable.originalScale;
                RunSpeed = DataManager.Instance.playerTable.runSpeed;
                transform.localScale = Vector3.one;
            }
        });
        #endregion
        Messenger.AddListener("StartBigUp", (int index) =>
        {
            CameraCtrl.Instance.Follow.CameraDistance = 7f;
            CameraCtrl.Instance.Follow.ShoulderOffset.y = 3;
            transform.DOLocalMoveY(1f, 1);
            transform.DOLocalRotate(new Vector3(0, 150, 0), 1);
            transform.DOScale(Vector3.one * 1.1f, 0.2f).OnComplete(delegate
            {
                transform.DOScale(Vector3.one * 0.7f, 0.2f).OnComplete(delegate
                {
                    transform.DOScale(Vector3.one * 1.4f, 0.3f).OnComplete(delegate
                    {
                        transform.DOScale(Vector3.one, 0.3f).OnComplete(delegate
                        {
                            transform.DOScale(Vector3.one * 1.8f, 0.4f).OnComplete(delegate
                            {
                                TimeManager.Instance.DelayCallBack(2f, delegate
                                {
                                    transform.DOLocalMoveY(0f, 1).OnComplete(delegate { CameraCtrl.Instance.CameraAdjust(); });
                                    transform.DOLocalRotate(new Vector3(0, 0, 0), 1);
                                    transform.DOScale(Vector3.one, 1);
                                });
                            });
                            CameraPlay.Radial(0.52f, 0.48f, 2f, 0.25f);
                            CameraPlay.Zoom(0.51f, 0.5f, 2f, 0.5f);
                        });
                    });
                });
            }).SetDelay(1.1f);
            AdsorbAllEnemy();
        });
    }

    public void InitInfo(bool IsPlayScaleAni = false)
    { 
        AssetBundleManager.Instance.CreatePrefab("Player." + DataManager.Instance.playerTable.monsterId.ToString(), (GameObject go) =>
        {
            RunSpeed = DataManager.Instance.playerTable.runSpeed;
            PlayerModel = go;
            go.transform.SetParent(ModelNode);
            go.name = DataManager.Instance.playerTable.monsterName;

            _animator = go.GetComponent<Animator>();
            _playerModelCtrl = go.GetComponent<PlayerModelCtrl>();
            meshRenderer = go.GetComponentInChildren<SkinnedMeshRenderer>();

            if (go.name == "巨鲲")
                go.transform.localPosition = new Vector3(0, 2f, 0);
            else if (go.name == "鸡蛇兽")
                go.transform.localPosition = new Vector3(0, 0f, 0f);
            else if (go.name == "烛龙")
                go.transform.localPosition = new Vector3(0, 0.1f, 0f);
            else
                go.transform.localPosition = new Vector3(0, -0.1f, -0.5f);
           
            if (IsPlayScaleAni)
            {
                Shader shader = Shader.Find("Custom/InnerGloss");
                var PlayerMaterial = meshRenderer.sharedMaterial;
                var oldShader = PlayerMaterial.shader;
                PlayerMaterial.shader = shader;
                float v = 5;
                DOTween.To(() => v, x => v = x, 0, 2.5f)
                    .OnUpdate(delegate
                    {
                        PlayerMaterial.SetFloat("_FresnelBright", v);
                    })
                    .OnComplete(delegate
                    {
                        PlayerMaterial.shader = oldShader;
                    });
                go.transform.localScale = Vector3.zero;
                go.transform.DOScale(Vector3.one * DataManager.Instance.playerTable.originalScale, 0.1f).OnComplete(delegate { canMove = true; });
                transform.localScale = Vector3.one;
            }
            else
            {
                go.transform.localScale = Vector3.one * DataManager.Instance.playerTable.originalScale; ;
                transform.localScale = Vector3.one;
            }
            if (SceneCtrl.Instance.BigScene.activeInHierarchy)
            {
                transform.position = SceneCtrl.Instance.GetBornPoint(DataManager.Instance.playerTable.lv).position;
                transform.rotation = SceneCtrl.Instance.GetBornPoint(DataManager.Instance.playerTable.lv).rotation;
            }               
            CameraCtrl.Instance._cinemachineTargetYaw = transform.eulerAngles.y - 360;

            go.transform.localRotation = Quaternion.Euler(Vector3.zero);          
            CameraCtrl.Instance.CameraAdjust();
        });                  
    }

    void Update()
    {
        GroundedCheck();
        if (canMove)
            JumpAndGravity();
        if (canMove && isDie == false)
            Move();      
    }  
   
    private void GroundedCheck()
    {       
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
        Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);        
    }
    private void JumpAndGravity()
    {
        if (Grounded && !isDie)
        {
            _fallTimeoutDelta = FallTimeout;
            if (_verticalVelocity < 0.0f)
                _verticalVelocity = -2;
        }
        else
        {
            _jumpTimeoutDelta = JumpTimeout;
            if (_fallTimeoutDelta >= 0.0f)
                _fallTimeoutDelta -= Time.deltaTime;
        }
        if (_verticalVelocity < _terminalVelocity)
        {
            _verticalVelocity += Gravity * Time.deltaTime;
        }       
    }
    float targetSpeed = 0f;
    float speedOffset = 0.1f;
    float currentHorizontalSpeed = 0;
    float inputMagnitude = 0;
    Vector3 inputDirection = Vector3.zero;
    Vector3 targetDirection = Vector3.zero;
    //移动
    private void Move()
    {
        if (_animator != null)
        {
            targetSpeed = RunSpeed;
            if (_input.move == Vector2.zero)
                targetSpeed = 0;
            currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
           
            inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;
            if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
                _speed = targetSpeed;
            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

            inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
            if (_input.move != Vector2.zero)
            {
                _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
                transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            }
            else
            {
                _animationBlend -= Time.deltaTime;
                if (_animationBlend <= 0)
                    _animationBlend = 0;
            }
             targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
            _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);
            _animator.SetFloat("Speed", _animationBlend);
            _animator.SetFloat("MotionSpeed", inputMagnitude);
        }        
    }

    public bool SetFreeSkill = false;
    public bool SkillComplete = true;
    //技能
    public void Skill()
    {       
        SkillComplete = false;
        SetFreeSkill = true;

        if (CheckClipName("Skill_1"))
            _animator.Play("Skill_1");
        else
            _animator.Play("Atk_1");
        TimeManager.Instance.DelayCallBack(1.5f, delegate { SkillComplete = true; });
    }
    //攻击
    bool isAtkCD = true;
    int index = 1;
    public void Attack()
    {       
        if (SkillComplete)
        {
            SetFreeSkill = false;
            ADManager._instance.onEvent("firstAttack");
            if (isAtkCD && isDie == false)
            {
                isAtkCD = false;                
                var atkString = "Atk_" + index;              
                if (CheckClipName(atkString))
                {
                    _animator.Play(atkString);
                    index += 1;
                }                   
                else
                {
                    _animator.Play("Atk_1");
                    index -= 1;
                }
                TimeManager.Instance.DelayCallBack(DataManager.Instance.otherSetting.AtkSpeed, delegate { isAtkCD = true; });               
            }           
        }                  
    }
    //吞噬
    public void Eat()
    {        
        SetFreeSkill = false;
        ADManager._instance.onEvent("firstEat");
        if (isAtkCD && isDie == false)
        {
            isAtkCD = false;
            if (CheckClipName("Atk_2"))
                _animator.Play("Atk_2");
            else
                _animator.Play("Atk_1");
            TimeManager.Instance.DelayCallBack(DataManager.Instance.otherSetting.AtkSpeed, delegate { isAtkCD = true; });
        }        
    }
    //死亡
    public void Die()
    {       
        isDie = true;             
        _animator.Play("Die");      
        canMove = false;         
        isGod = true;
        TimeManager.Instance.DelayCallBack(1.5f, delegate
        {
            MusicManager.Instance.PlaySound(2);
            GameManager.Instance.LosePanel.SetActive(true);
        });       
    }
    //进阶吸附附近的敌人
    void AdsorbAllEnemy()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 30, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].CompareTag("Enemy"))
                {
                    var currentEnemyAi = colliders[i].GetComponent<EnemyAi>();
                    if (currentEnemyAi.currentEnemyInfo.enemyType == EnemyType.巨鲲 || currentEnemyAi.currentEnemyInfo.enemyType == EnemyType.九尾)
                        return;
                    currentEnemyAi.navMeshAgent.enabled = false;
                    currentEnemyAi.transform.DOMove(transform.position + Vector3.up * 1.8f, 2)
                        .OnComplete(delegate
                        {
                            if (currentEnemyAi.dissolve)
                            {
                                currentEnemyAi.dissolve.FadeOut();
                                currentEnemyAi.gameObject.SetActive(false);
                            }
                            else
                                currentEnemyAi.gameObject.SetActive(false);

                        });
                    currentEnemyAi.hpPanel.gameObject.SetActive(false);
                    currentEnemyAi.UpdateEnemyHp(99999);
                    HUDText.Instance.Add("- " + 99999, colliders[i].transform.position, Color.white, AniType.Damage);
                }
            }
        }
    }

    public void UpdatePlayerHp(int damage)
    {       
        if (isGod == false)
        {
            _animator.Play("Hurt");
            CancelInvoke("PlayerAutoReceive");
            Messenger.Broadcast("ShowHitImgAni");//展示受击动画  
            CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
            if (GameManager.Instance.isGodWarMode)
                DataManager.Instance.gDModeData.Hp -= damage;
            else
                DataManager.Instance.playerTable.hp -= damage;

            HUDText.Instance.Add("<color=green>- " + damage+"</color>", transform.position, Color.white, AniType.Damage);           

            if (GameManager.Instance.isGodWarMode)
            {
                if (DataManager.Instance.gDModeData.Hp <= 0)
                {
                    DataManager.Instance.gDModeData.Hp = 0;
                    Die();
                }
            }
            else
            {
                if (DataManager.Instance.playerTable.hp <= 0)
                {
                    DataManager.Instance.playerTable.hp = 0;
                    Die();
                }
            }           
            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息            
        }
    }

    //自动恢复
    IEnumerator AutoRecive()
    {
        if (DataManager.Instance.playerTable.hp < DataManager.Instance.playerTable.maxHp)
        {
            HealthLoopEffect.SetActive(true);
            DataManager.Instance.playerTable.hp += (int)(DataManager.Instance.playerTable.maxHp * DataManager.Instance.otherSetting.PlayerReceiveRate);
            if (DataManager.Instance.playerTable.hp >= DataManager.Instance.playerTable.maxHp)
            {
                HealthLoopEffect.SetActive(true);
                DataManager.Instance.playerTable.hp = DataManager.Instance.playerTable.maxHp;
                StopCoroutine(AutoRecive());
            }
            HUDText.Instance.Add("<color=green>+"
                + (int)(DataManager.Instance.playerTable.maxHp * DataManager.Instance.otherSetting.PlayerReceiveRate)
                + "</color>", transform.position, Color.white, AniType.Recover);
            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            yield return new WaitForSeconds(3);            
        }                
    }
    public bool CheckClipName(string clipName)
    {
        AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clipName == clips[i].name)
                return true;
        }
        return false;
    }

    #region 技能相关
    [HideInInspector]
    public Skill skill;
    [HideInInspector]
    public List<GameObject> SkillGoList = new List<GameObject>();
    public void EnablePlayerSkill()//检测玩家技能
    {
        if (DataManager.Instance.playerTable.skillName != string.Empty)//有技能
        {
            AssetBundleManager.Instance.CreatePrefab("Skill." + DataManager.Instance.playerTable.skillName, (GameObject go) =>
            {
                go.transform.SetParent(PlayerModel.transform);
                skill = go.GetComponent<Skill>();
                go.name = skill.SkillName;
                SkillGoList.Add(go);
                DataManager.Instance.playerTable.skillCD = DataManager.Instance.playerTable.skillCd;
                Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
                PlayerPrefs.SetString(skill.SkillName, skill.SkillName);
                PlayerPrefs.SetString("CurrentSkillName", skill.SkillName);
            });
        }
        else
            Messenger.Broadcast("EnableSkill", false, string.Empty, (Sprite)null);
    }
    public void ChangeSkill()//更换技能
    {
        Messenger.AddListener("ChangeSkill", (string skillName) =>
        {
            if (SkillGoList.Count > 0)
            {
                for (int i = 0; i < SkillGoList.Count; i++)
                {
                    Destroy(SkillGoList[i]);
                    SkillGoList.RemoveAt(i);
                }
            }
            AssetBundleManager.Instance.CreatePrefab("Skill." + skillName, (GameObject go) =>
            {
                go.transform.SetParent(PlayerModel.transform);
                skill = go.GetComponent<Skill>();
                go.name = skill.SkillName;
                SkillGoList.Add(go);
                Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
            });                     
        });
    }
    #endregion
}