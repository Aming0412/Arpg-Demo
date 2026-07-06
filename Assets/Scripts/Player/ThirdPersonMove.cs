using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;

public class ThirdPersonMove : MonoBehaviour
{
    private CharacterController CC;
    private PlayerController PC;
    private ThirdPersonCam TPC;
    private PlayerHealth PH;
    private GameObject _mainCamera;
    private Animator _animator;
    public Vector3 targetDir { get; private set; }
    public Vector2 _move { get; private set; }
    private float walkSpeed = 1.5f;
    private float runSpeed = 4f;
    private float sprintSpeed = 5.5f;
    float _targetRot = 0.0f;
    public float RotationSmoothTime = 0.1f;
    float _rotationVelocity;
    private bool wasLockSprinting;

    void Start()
    {
        if (_mainCamera == null)
        {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }

        CC = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        TPC = GetComponent<ThirdPersonCam>();
        PC = GetComponent<PlayerController>();
        PH = GetComponent<PlayerHealth>();
    }

    void Update()
    {

        if (PH.IsDead()) return;

        if (TPC.m_lock && TPC.lockTarget == null)
        {
            TPC.CancelLockKeepView();
        }

        bool lockSprinting = TPC.m_lock && PC.IsSprint() && _move != Vector2.zero;

        if (TPC.m_lock)
        {
            if (lockSprinting)
                LockSprint();
            else
                LockMove(wasLockSprinting && !lockSprinting);
        }
        else
        {
            //清空AxisX
            _animator.SetFloat("AxisX", 0f);
            FreeMove();
        }

        wasLockSprinting = lockSprinting;

    }

    private float GetLocomotionSpeed()
    {
        if (PC.IsMoveHealing()) return walkSpeed;
        if (PC.IsSprint()) return sprintSpeed;
        if (PC.IsWalking()) return walkSpeed;
        return runSpeed;
    }

    public void FreeMove()
    {
        if (_move != Vector2.zero)
        {
            if (PC.GetCurMotion().allowRotate)
            {
                //计算输入方向，将其转化为世界空间
                Vector3 inputDir = new Vector3(_move.x, 0.0f, _move.y).normalized;
                //计算目标旋转角度
                _targetRot = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                //平滑地旋转玩家
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRot, ref _rotationVelocity, RotationSmoothTime);
                //旋转玩家
                transform.rotation = Quaternion.Euler(0f, rotation, 0f);
                //计算移动方向
                targetDir = Quaternion.Euler(0f, _targetRot, 0f) * Vector3.forward;
            }
            if (!PC.GetCurMotion().ApplyRM)
            {
                float curSpeed = GetLocomotionSpeed();
                //移动玩家
                CC.Move(targetDir * (curSpeed * Time.deltaTime));
            }
        }

        var axisY = _animator.GetFloat("AxisY");
        axisY = Mathf.MoveTowards(axisY, _move.magnitude, 6f * Time.deltaTime);
        _animator.SetFloat("AxisY", axisY);
    }

    public void LockSprint()
    {
        if (_move != Vector2.zero)
        {
            if (PC.GetCurMotion().allowRotate)
            {
                //计算输入方向，将其转化为世界空间
                Vector3 inputDir = new Vector3(_move.x, 0.0f, _move.y).normalized;
                //计算目标旋转角度
                _targetRot = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
                //平滑地旋转玩家
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRot, ref _rotationVelocity, RotationSmoothTime);
                //旋转玩家
                transform.rotation = Quaternion.Euler(0f, rotation, 0f);
                //计算移动方向
                targetDir = Quaternion.Euler(0f, _targetRot, 0f) * Vector3.forward;
            }
            if (!PC.GetCurMotion().ApplyRM)
            {
                //移动玩家
                CC.Move(targetDir * (sprintSpeed * Time.deltaTime));
            }
        }

        //清空AxisX，奔跑用前进混合
        _animator.SetFloat("AxisX", 0f);
        var axisY = _animator.GetFloat("AxisY");
        axisY = Mathf.MoveTowards(axisY, _move.magnitude, 6f * Time.deltaTime);
        _animator.SetFloat("AxisY", axisY);
    }

    public void LockMove(bool fastReorient = false)
    {
        //计算出目标方向，去掉Y轴影响
        var dir = TPC.lockTarget.position - transform.position;
        dir.y = 0;
        //计算出旋转角度
        var rotation = Quaternion.LookRotation(dir);
        //平滑旋转，刚结束锁定奔跑时加快修正朝向
        float rotSpeed = fastReorient ? 10f : 10f;
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotSpeed * Time.deltaTime);
        //取得原有数值轴
        var axisX = _animator.GetFloat("AxisX");
        var axisY = _animator.GetFloat("AxisY");
        //计算平滑改变
        axisX = Mathf.MoveTowards(axisX, _move.x, 6f * Time.deltaTime);
        axisY = Mathf.MoveTowards(axisY, _move.y, 6f * Time.deltaTime);
        //更新动画参数
        _animator.SetFloat("AxisX", axisX);
        _animator.SetFloat("AxisY", axisY);

        if (!PC.GetCurMotion().ApplyRM)
        {
            Vector3 moveDir = transform.forward * axisY + transform.right * axisX;
            float curSpeed = GetLocomotionSpeed();
            CC.Move(moveDir * (curSpeed * Time.deltaTime));
        }
    }
    public void OnMove(InputValue value)
    {
        _move = value.Get<Vector2>();
    }
}
