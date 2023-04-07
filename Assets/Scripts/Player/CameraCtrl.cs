using UnityEngine;
using System.Collections;
using Cinemachine;

public class CameraCtrl : MonoBehaviour
{

    public static CameraCtrl Instance;

    [Header("高清虚拟相机")]
    [Header("跟随对象")]
    public GameObject CinemachineCameraTarget;
    [Header("上移角度")]
    public float TopClamp = 70.0f;
    [Header("下移角度 ")]
    public float BottomClamp = -30.0f;
    [Header("额外的角度来覆盖相机。 有用微调相机位置时锁定")]
    public float CameraAngleOverride = 0;
    [Header("用于锁定相机在所有轴上的位置")]
    public bool LockCameraPosition = false;

    [Range(1, 3)]
    public float rotSpeed = 1f;

    [HideInInspector]
    public StarterAssets.StarterAssetsInputs _input; 
    public CinemachineVirtualCamera VirtualCamera;
    public CinemachineComposer Arm;
    public Cinemachine3rdPersonFollow Follow;
    [HideInInspector]
    public float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;
    private const float _threshold = 0.01f;


    private void Awake()
    {
        Instance = this;      
        Follow = VirtualCamera.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        Arm = VirtualCamera.GetCinemachineComponent<CinemachineComposer>();       
    }

    private void Start()
    {
        CameraAdjust();

        Follow.CameraDistance = PlayerPrefs.GetFloat("Distance", LevelMgr.Instance.playerTable.cameraDis);
        Follow.ShoulderOffset.y = PlayerPrefs.GetFloat("Hight", LevelMgr.Instance.playerTable.cameraHight);
        VirtualCamera.m_Lens.FarClipPlane = PlayerPrefs.GetFloat("View", DataManager.Instance.otherSetting.CameraDis);

        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {
                Follow.CameraDistance = DataManager.Instance.gDModeData.CameDis;
                Follow.ShoulderOffset.y = DataManager.Instance.gDModeData.ShoulderOffset;
                Arm.m_TrackedObjectOffset.y = DataManager.Instance.gDModeData.ArmOffset;
                VirtualCamera.m_Lens.FarClipPlane = 200f;
            }
            else
            {
                CameraAdjust();
            }
               
        });
        #endregion       
    }

    public void CameraAdjust()
    {
        Follow.CameraDistance = LevelMgr.Instance.playerTable.cameraDis;
        Follow.ShoulderOffset.y = LevelMgr.Instance.playerTable.cameraHight;
        Arm.m_TrackedObjectOffset.y = LevelMgr.Instance.playerTable.cameraOffset;
        Follow.CameraDistance = PlayerPrefs.GetFloat("Distance", LevelMgr.Instance.playerTable.cameraDis);
        Follow.ShoulderOffset.y = PlayerPrefs.GetFloat("Hight", LevelMgr.Instance.playerTable.cameraHight);
    }
    private void LateUpdate()
    {
        CameraRotation();        
    }

    private void CameraRotation()
    {
        _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
        _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);        
        CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride, _cinemachineTargetYaw, 0.0f);
    }

    public void CameraRotationDrag()
    {
        if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
        {
            _cinemachineTargetYaw += _input.look.x * 0.02f * rotSpeed;
            _cinemachineTargetPitch += _input.look.y * 0.02f * rotSpeed;
        }
    }

    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    #region 相机震动

    public void PlayCameraShake()
    {
        CameraShake();
    }

    public void CameraShake()
    {
        HitPause();
        TakeShake();
    }
    public void HitPause(int duration = 1)
    {
        StartCoroutine(Pause(duration));
    }
    IEnumerator Pause(int duration = 1)
    {
        float pauseTime = duration / 60f;
        Time.timeScale = 0;
        yield return new WaitForSecondsRealtime(pauseTime);
        Time.timeScale = 1;
    }  

    public void TakeShake(float duration = 0.25f, float strength = 0.25f)
    {
        StartCoroutine(Shake(duration, strength));
    }
    IEnumerator Shake(float duration, float strength)
    {       
        Transform camera = CinemachineCameraTarget.transform;
        Vector3 startPos = camera.position;
        while (duration > 0)
        {
            camera.position = UnityEngine.Random.insideUnitSphere * strength + startPos;
            duration -= Time.deltaTime;
            yield return null;
        }
        camera.position = startPos;
       
    }
    #endregion
}
