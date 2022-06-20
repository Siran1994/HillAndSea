using UnityEngine.InputSystem;
using UnityEngine;
using StarterAssets;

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
    public float CameraAngleOverride = 0.0f;
    [Header("用于锁定相机在所有轴上的位置")]
    public bool LockCameraPosition = false;

    [Range(1, 3)]
    public float rotSpeed = 1f;

    [HideInInspector]
    public StarterAssetsInputs _input;
    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;
    private const float _threshold = 0.01f;

    private void Awake()
    {
        Instance = this;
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
        Debug.Log(_input.look.sqrMagnitude);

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
}
