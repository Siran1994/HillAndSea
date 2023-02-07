using cakeslice;
using StarterAssets;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;  
    [Header("奔跑")]
    public float RunSpeed;
    [Header("旋转速度")]
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;
    [Header("加减速")]
    public float SpeedChangeRate = 10.0f;
    [HideInInspector]
    public Transform ModelNode;
    [HideInInspector]
    public SkinnedMeshRenderer meshRenderer;
    [HideInInspector]
    public Animator _animator;
    [HideInInspector]
    public GameObject PlayerModel;
    public GameObject HealthLoopEffect;
    public GameObject ExperienceEffect;
    public GameObject RunEffect;
    [HideInInspector]
    public GameObject _mainCamera;
    [HideInInspector]
    public OutlineEffect outlineEffect;
    private CharacterController _controller;
    private StarterAssetsInputs _input;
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
        TryGetComponent(out _controller);
        TryGetComponent(out _input);
       
        InitInfo();//根据玩家的选择  
        ChangeSkill();
    }
    public void InitInfo(bool IsPlayScaleAni = false)
    {        
        RunSpeed = PlayerTable.Instance.runSpeed;     
        PlayerModel = Instantiate(PlayerTable.Instance.prefab, ModelNode);
        PlayerModel.name = PlayerTable.Instance.monsterName;
        if (PlayerModel.name == "巨鲲") 
            PlayerModel.transform.localPosition = new Vector3(0, 2f, 0);
        else if (PlayerModel.name == "鸡蛇兽")
            PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
        else if (PlayerModel.name == "烛龙")
            PlayerModel.transform.localPosition = new Vector3(0, 0.1f, 0f);
        else
            PlayerModel.transform.localPosition = new Vector3(0, -0.1f, -0.5f);

        meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();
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
            PlayerModel.transform.localScale = Vector3.zero;
            PlayerModel.transform.DOScale(Vector3.one * PlayerTable.Instance.originalScale, 0.1f).OnComplete(delegate { canMove = true; });           
            transform.localScale = Vector3.one;
        }
        else
        {
            PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.originalScale;           ;
            transform.localScale = Vector3.one;
        }
           
        _animator = PlayerModel.GetComponent<Animator>();     
        
        transform.position = SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).position;
        transform.rotation= SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).rotation;
        CameraCtrl.Instance._cinemachineTargetYaw = transform.eulerAngles.y - 360;
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {                
                PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).originalScale;
                RunSpeed = GDModeData.Instance.runSpeed;
                transform.localScale = Vector3.one * PlayerTable.Instance.gdModeScale * 0.45f;
            }               
            else
            {
                PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.originalScale;                
                RunSpeed = PlayerTable.Instance.runSpeed;
                transform.localScale = Vector3.one;
            }                
        });
        #endregion
        CameraCtrl.Instance.CameraAdjust();           
    }

    public bool isAutoRecive = false;
    float interval = 0;
    private void Update()
    {
        GroundedCheck();
        if (canMove)
            JumpAndGravity();
        if (canMove && isDie == false)
            Move();
        if (isAutoRecive && PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
        {
            HealthLoopEffect.SetActive(true);

            interval += Time.deltaTime;
            if (interval >= 3)
            {
                interval = 0;
                PlayerTable.Instance.hp += (int)(PlayerTable.Instance.maxHp * 0.15f);
                if (PlayerTable.Instance.hp >= PlayerTable.Instance.maxHp)
                {
                    isAutoRecive = false;
                    PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                }
                HUDText.Instance.Add("<color=green>+" 
                    + (int)(PlayerTable.Instance.maxHp *OtherSetting.Instance.PlayerReceiveRate) 
                    + "</color>", transform.position, Color.white, AniType.Recover);
                Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            }                       
        }
        else
            HealthLoopEffect.SetActive(false);        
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
   
    //移动
    private void Move()
    {
        float targetSpeed;       
        targetSpeed = RunSpeed;        
        if (_input.move == Vector2.zero) targetSpeed = 0.0f;        
        float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
        float speedOffset = 0.1f;
        float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;       
        if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
        {           
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);           
            _speed = Mathf.Round(_speed * 1000f) / 1000f;
        }
        else
            _speed = targetSpeed;
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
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
           
        Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
       
        _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

        _animator.SetFloat("Speed", _animationBlend);
        _animator.SetFloat("MotionSpeed", inputMagnitude);            
    }

    public bool SetFreeSkill = false;
    public bool SkillComplete = true;
    //技能
    public void Skill()
    {
        MusicManager.Instance.PlaySound(12);
        SkillComplete = false;
        SetFreeSkill = true;

        if (CheckClipName("Skill_1"))
            _animator.Play("Skill_1");
        else
            _animator.Play("Atk_1");
        TimeManager.DelayCallBack(1.5f, delegate { SkillComplete = true; });
    }

    //攻击
    bool isAtkCD = true;
    int index = 1;
    public void Attack()
    {
        MusicManager.Instance.PlaySound(12);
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
                Invoke("Delay_ResetAtkCD", OtherSetting.Instance.AtkSpeed);
            }
            isAutoRecive = false;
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
            Invoke("Delay_ResetAtkCD", 1.5f);           
        }
        isAutoRecive = false;
    }
    //死亡
    public void Die()
    {
        isDie = true;             
        _animator.Play("Die");      
        canMove = false;        
        isAutoRecive = false;
        isGod = true;
        TimeManager.DelayCallBack(1.5f, delegate
        {
            MusicManager.Instance.PlaySound(2);
            GameManager.Instance.LosePanel.SetActive(true);
        });       
    }
 
    private void Delay_ResetAtkCD()
    {        
        isAtkCD = true;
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
                GDModeData.Instance.Hp -= damage;
            else
                PlayerTable.Instance.hp -= damage;

            HUDText.Instance.Add("<color=green>- " + damage+"</color>", transform.position, Color.white, AniType.Damage);
            if (GameManager.Instance.isGodWarMode)
            {
                if (GDModeData.Instance.Hp <= 0)
                {
                    GDModeData.Instance.Hp = 0;
                    Die();
                }
            }
            else
            {
                if (PlayerTable.Instance.hp <= 0)
                {
                    PlayerTable.Instance.hp = 0;
                    Die();
                }
            }           
            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            isAutoRecive = false;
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
        if (PlayerTable.Instance.skill)//有技能
        {
            var go = Instantiate(PlayerTable.Instance.skill, PlayerModel.transform);
            skill = go.GetComponent<Skill>();
            go.name = skill.SkillName;
            SkillGoList.Add(go);
            PlayerTable.Instance.skillCD = PlayerTable.Instance.skillCd;
            Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
            PlayerPrefs.SetString(skill.SkillName, skill.SkillName);
            PlayerPrefs.SetString("CurrentSkillName", skill.SkillName);
        }
        else
        {
            if (SceneManager.GetActiveScene().buildIndex != 1)
                Messenger.Broadcast("EnableSkill", false, string.Empty, (Sprite)null);
        }            
    }
    public void ChangeSkill()//更换技能
    {
        Messenger.AddListener("ChangeSkill", (GameObject skillInstance) =>
        {
            if (SkillGoList.Count > 0)
            {
                for (int i = 0; i < SkillGoList.Count; i++)
                {
                    Destroy(SkillGoList[i]);
                    SkillGoList.RemoveAt(i);
                }
            }
            var go = Instantiate(skillInstance, PlayerModel.transform);
            skill = go.GetComponent<Skill>();
            go.name = skill.SkillName;
            SkillGoList.Add(go);
            Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
        });
    }
    #endregion
}