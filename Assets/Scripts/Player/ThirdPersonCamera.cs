using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCam : MonoBehaviour
{
    private GameObject _mainCamera;
    private Vector2 _look;
    [Header("Cinemachine")]
    [Tooltip("跟随的目标")]
    public GameObject CameraTarget;
    [Tooltip("跟随的玩家角色")]
    public Transform player;
    [Tooltip("上移动的最大角度")]
    public float TopClamp = 60.0f;
    [Tooltip("下移动的最大角度")]
    public float BottomClamp = -10.0f;
    [Tooltip("视角速度")]
    public float LookSpeed = 5.0f;
    private Vector3 currentVelocity = Vector3.zero;

    [Header("锁定系统")]
    public Transform lockTarget;   // 锁定的敌人
    public bool m_lock = false; // 是否锁定状态
    public float lockSmooth = 3f;  // 锁定旋转平滑度
    public Vector3 lockOffset = new Vector3(0, 0, 0);//偏移
    private List<Transform> nearbyEnemies = new List<Transform>();//敌人位置列表
    private int curEnemyIndex = 0;//当前敌人索引

    private const float _threshold = 0.01f;
    private float _cinemachineTargetYaw;
    private float _cinemachineTargetPitch;
    void Start()
    {
        if (_mainCamera == null)
        {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }
        _cinemachineTargetYaw = CameraTarget.transform.rotation.eulerAngles.y;
    }

    void Update()
    {
        UpdateNearbyEnemies();

        if (Input.GetMouseButtonDown(2))
        {
            // m_lock = !m_lock;
            if (!m_lock) // 如果当前没锁定，就找最近敌人
            {
                FindNearestEnemy();
                if (lockTarget != null)
                {
                    m_lock = true;
                }
            }
            else // 如果已锁定，再次按键则解锁
            {
                CancelLockKeepView();
            }
        }

        if (m_lock)
        {
            LockLook();
        }
        else
        {
            FreeLook();
        }
    }

    void LateUpdate()
    {

    }

    //自由视角
    public void FreeLook()
    {
        if (player != null && !m_lock)
        {
            CameraTarget.transform.position = Vector3.SmoothDamp(CameraTarget.transform.position, player.position, ref currentVelocity, 0.08f);
        }

        if (_look.sqrMagnitude >= _threshold)
        {
            _cinemachineTargetYaw += _look.x * LookSpeed * Time.deltaTime;
            _cinemachineTargetPitch -= _look.y * LookSpeed * Time.deltaTime;
        }

        _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
        _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

        CameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0.0f);
    }

    //锁定视角
    void LockLook()
    {

        if (player != null)
        {
            CameraTarget.transform.position = Vector3.SmoothDamp(CameraTarget.transform.position, player.position, ref currentVelocity, 0.2f);
        }

        if (lockTarget == null) return;

        // 计算从 CameraTarget 指向敌人的方向
        Vector3 direction = ((lockTarget.position + lockOffset) - CameraTarget.transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        // 平滑旋转相机朝向敌人
        CameraTarget.transform.rotation = Quaternion.Slerp(CameraTarget.transform.rotation, targetRotation, Time.deltaTime * lockSmooth);
    }

    //找距离最近的敌人
    private void FindNearestEnemy()
    {
        // 找到场景里所有带 "Enemy" Tag 的物体，并存进一个数组
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("EnemyTarget");
        //清空上次保存“范围内的敌人”
        nearbyEnemies.Clear();
        //定义一个变量，保存找到的最近敌人距离（默认无限大）
        float minDistance = Mathf.Infinity;
        //定义一个transform，保存最近敌人的位置
        Transform nearestEnemy = null;

        //遍历场景中所有带Tag的敌人
        foreach (GameObject enemy in enemies)
        {
            //计算玩家与敌人的距离
            float distance = Vector3.Distance(player.position, enemy.transform.position);
            //如果距离小于等于20f且是最近的
            if (distance <= 20f)
            {
                //将符合条件的敌人添加进列表
                nearbyEnemies.Add(enemy.transform);

                if (distance < minDistance)
                {
                    //更新最近距离
                    minDistance = distance;
                    //更新这个最近敌人的位置
                    nearestEnemy = enemy.transform;
                }
            }
        }

        if (nearestEnemy != null)
        {
            lockTarget = nearestEnemy;
            // 在附近敌人列表里找到这个最近敌人的索引，保存下来
            curEnemyIndex = nearbyEnemies.IndexOf(nearestEnemy);
        }
        else
        {
            lockTarget = null;
            // 设置索引为 -1，表示当前没有可用的敌人
            curEnemyIndex = -1;
        }
    }

    //更新敌人位置（是否走进10m内）
    public void UpdateNearbyEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("EnemyTarget");
        nearbyEnemies.Clear();

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(player.position, enemy.transform.position);
            if (distance <= 10f)
            {
                nearbyEnemies.Add(enemy.transform);
            }
        }
    }

    public void OnScroll(InputValue value)
    {
        //鼠标滚轮
        Vector2 scroll = value.Get<Vector2>();

        if (m_lock && nearbyEnemies.Count > 1)
        {
            if (scroll.y > 0)//鼠标向上滚
            {
                //当前索引 +1，然后对敌人数取模，保证循环切换
                curEnemyIndex = (curEnemyIndex + 1) % nearbyEnemies.Count;
                // 更新锁定目标为新的敌人
                lockTarget = nearbyEnemies[curEnemyIndex];
            }
            else if (scroll.y < 0)
            {
                // 当前索引 -1，如果小于 0，就加上 Count，保证循环到最后一个敌人
                curEnemyIndex = (curEnemyIndex - 1 + nearbyEnemies.Count) % nearbyEnemies.Count;
                // 更新锁定目标为新的敌人
                lockTarget = nearbyEnemies[curEnemyIndex];
            }
        }
    }

    private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    public void OnLook(InputValue value)
    {
        _look = value.Get<Vector2>();
    }

    public void CancelLockKeepView()
    {
        SyncFreeLookAnglesToCurrentView();
        m_lock = false;
        lockTarget = null;
    }

    private void SyncFreeLookAnglesToCurrentView()
    {
        Vector3 currentEuler = CameraTarget.transform.rotation.eulerAngles;
        _cinemachineTargetYaw = currentEuler.y;
        _cinemachineTargetPitch = NormalizeAngle(currentEuler.x);
        _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);
    }

    private static float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    public bool IsLock() => m_lock;
}
