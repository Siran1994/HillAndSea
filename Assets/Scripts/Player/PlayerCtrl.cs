using cakeslice;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;  

    public PlayerInfo currentPlayerData;

    [Header("Player")]
    [Header("移动速度")]
    public float MoveSpeed = 4.0f;   
    [Header("奔跑")]
    public float RunSpeed = 6f;
    [Header("旋转速度")]
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;
    [Header("加减速")]
    public float SpeedChangeRate = 10.0f;
    [Header("模型挂点")]
    public Transform ModelNode;
    public SkinnedMeshRenderer meshRenderer;
    public bl_HUDText HUDRoot;
    [HideInInspector]
    public GameObject PlayerModel;

    // player
    public float _speed;
    private float _animationBlend;
    private float _targetRotation = 0.0f;
    private float _rotationVelocity;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;

    private Animator _animator;
    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private GameObject _mainCamera;
   
    public bool canMove = true;
    public bool isDie = false;

    public OutlineEffect outlineEffect;

    void Awake()
    {
        Instance = this;       
    }
    void Start()
    {
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");     
        TryGetComponent(out _controller);
        TryGetComponent(out _input);   
        
        var MonsterID= PlayerPrefs.GetInt("MonsterID", 0);
        InitInfo((PlayerType)MonsterID);//根据玩家的选择

        
    }
    public void InitInfo(PlayerType playerType)
    {       
        currentPlayerData = PlayerTable.Instance.GetPlayerInfo(playerType);
        MoveSpeed = currentPlayerData.walkSpeed;
        RunSpeed = currentPlayerData.runSpeed;
        PlayerModel = Instantiate(currentPlayerData.prefab, ModelNode);
        PlayerModel.transform.localScale = Vector3.one * currentPlayerData.scaleRate;
        _animator = PlayerModel.GetComponent<Animator>();        
        meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();
    }
   

    private void Update()
    {      
        if (canMove)
            Move();     
    }     
    //移动
    private void Move()
    {
        float targetSpeed;
        targetSpeed = UICanvasControllerInput.isRun ? RunSpeed : MoveSpeed;
        targetSpeed = _input.sprint ? RunSpeed : MoveSpeed;
        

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
        {
            _speed = targetSpeed;
        }
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);


        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
        if (_input.move != Vector2.zero)
        {
            _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            isInIdle = false;
            CancelInvoke("PlayerAutoReceive");
        }
        Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
       
        _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

        _animator.SetFloat("Speed", _animationBlend);
        _animator.SetFloat("MotionSpeed", inputMagnitude);

        if (targetSpeed == 0 && isInIdle == false)
        {
            isInIdle = true;
            AutoRecive();
        }

        transform.position = new Vector3(transform.position.x, 0, transform.position.z);
    }


    void AutoRecive()//自动恢复
    {
        Debug.Log("1111111");
        if (currentPlayerData.hp <= currentPlayerData.maxHp)
            InvokeRepeating("PlayerAutoReceive", 6, 3);
    }
    void PlayerAutoReceive()
    {
        currentPlayerData.hp += currentPlayerData.hpReceiveRate;       
        HUDRoot.NewText("+ " + (int)currentPlayerData.hpReceiveRate, this.transform, Color.green, 4, 20f, -1f, 2.2f, bl_Guidance.Up);
        if (currentPlayerData.hp >= currentPlayerData.maxHp)
        {
            CancelInvoke("PlayerAutoReceive");
            currentPlayerData.hp = currentPlayerData.maxHp;
        }
        Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
    }

    bool isInIdle = true;

    //攻击
    bool isAtkCD = true;
    public void Attack()
    {
        if (isAtkCD)
        {
            isAtkCD = false;
            var atkString = "Atk_" + Random.Range(1, 3);
            if (CheckClipName(atkString))
            {
                _animator.Play(atkString);
            }
            else
            {
                _animator.Play("Atk_1");
            }
           
            Invoke("Delay_ResetAtkCD", 1.5f);
            CancelInvoke("PlayerAutoReceive");
        }
       
    }
    //吞噬
    public void Eat()
    {
        if (isAtkCD)
        {
            isAtkCD = false;
            if (CheckClipName("Atk_2"))
            {
                _animator.Play("Atk_2");
            }
            else
            {
                _animator.Play("Atk_1");
            }           
           
            Invoke("Delay_ResetAtkCD", 1.5f);
            CancelInvoke("PlayerAutoReceive");
        }
    }

    //死亡
    public void Die()
    {
        //SoundManager.instance.PlaySound(SoundName.playerDie);
        _animator.Play("Die");      
        canMove = false;
        isDie = true;
    }


    private void Delay_ResetAtkCD()
    {        
        isAtkCD = true;
    }

    public void UpdatePlayerHp(float damage)
    {
        CancelInvoke("PlayerAutoReceive");
        Messenger.Broadcast("ShowHitImgAni");//展示受击动画  
        currentPlayerData.hp -= damage;
        HUDRoot.NewText("- " + (int)damage, transform, Color.green, 4, 20f, -1f, 2.2f, bl_Guidance.LeftDown);
        if (currentPlayerData.hp <= 0)
        {
            currentPlayerData.hp = 0;
            Die();
        }
        Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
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


    #region 提示模块
    [Header("[吐司提示]")]
    public Text tipsText;

    public void ShowMissonTips(string tipsMessage)
    {
        tipsText.transform.parent.gameObject.SetActive(true);
        tipsText.text = tipsMessage;
        tipsText.transform.parent.SetAsLastSibling();
        CancelInvoke("HideMissonTips");
        Invoke("HideMissonTips", 3);
    }

    private void HideMissonTips()
    {
        tipsText.transform.parent.gameObject.SetActive(false);
    }
    #endregion

}