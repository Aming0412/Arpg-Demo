using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Transform EnemyTransform;
    private PlayerController PC;
    private GameObject currentFollowAtkBox;
    private EnemyHealth EH;
    void Start()
    {
        PC = GetComponent<PlayerController>();
        EH = GetComponent<EnemyHealth>();
        GameObject Enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (Enemy != null)
        {
            EnemyTransform = Enemy.transform;
        }
    }
    /// <summary>
    /// 固定攻击盒
    /// </summary>
    public void CreateAtkBox(int atkBoxIndex)
    {
        // 防止闪避和受击中生成攻击盒
        if (PC.GetCurMotion().motionType == MotionType.Avoid ||
            PC.GetCurMotion().motionType == MotionType.Hit)
            return;
        {
            // 判空和索引检查
            if (PC.GetCurMotion() == null ||
                atkBoxIndex < 0 ||
                atkBoxIndex >= PC.GetCurMotion().atkBoxSettings.Length)
                return;
            // 获取攻击盒配置
            AttackBoxSettings attackBoxSettings = PC.GetCurMotion().atkBoxSettings[atkBoxIndex];
            GameObject atkBoxGb = AttackBoxPool.Instance.Get(transform.position, transform.rotation);
            if (atkBoxGb == null)
                return;
            atkBoxGb.GetComponent<AttackBoxController>().InitialAttackBox(attackBoxSettings);
            StartCoroutine(ReturnAtkBoxCoroutine(atkBoxGb, attackBoxSettings.hideTime));
        }
    }

    /// <summary>
    /// 跟随攻击盒
    /// </summary>
    public void CreateFollowAtkBox(int atkBoxIndex)
    {
        if (PC.GetCurMotion() == null ||
            atkBoxIndex < 0 ||
            atkBoxIndex >= PC.GetCurMotion().atkBoxSettings.Length)
            return;
        if (PC.GetCurMotion().motionType == MotionType.Avoid ||
            PC.GetCurMotion().motionType == MotionType.Hit)
            return;
        AttackBoxSettings settings = PC.GetCurMotion().atkBoxSettings[atkBoxIndex];
        GameObject atkBoxGb = AttackBoxPool.Instance.Get(transform.position, transform.rotation);
        if (atkBoxGb == null) return;
        atkBoxGb.GetComponent<AttackBoxController>().InitialFollowAttackBox(settings, transform);
        currentFollowAtkBox = atkBoxGb;

        StartCoroutine(ReturnAtkBoxCoroutine(atkBoxGb, settings.hideTime));
    }


    /// <summary>
    /// 移动攻击盒
    /// </summary>
    public void CreateMovingAtkBox(int atkBoxIndex)
    {
        // 防止闪避和受击中生成攻击盒
        if (PC.GetCurMotion().motionType == MotionType.Avoid ||
            PC.GetCurMotion().motionType == MotionType.Hit)
            return;
        {
            // 判空和索引检查
            if (PC.GetCurMotion() == null ||
                atkBoxIndex < 0 ||
                atkBoxIndex >= PC.GetCurMotion().atkBoxSettings.Length)
                return;
            // 获取攻击盒配置
            AttackBoxSettings attackBoxSettings = PC.GetCurMotion().atkBoxSettings[atkBoxIndex];
            // 生成攻击盒预制体
            GameObject atkBoxPrefab = Resources.Load<GameObject>("AttackBox");
            GameObject atkBoxGb = Instantiate(atkBoxPrefab, transform.position, transform.rotation);
            //这里假设移动攻击盒方向是角色正前方，速度写死或用配置
            Vector3 direction = transform.forward;
            float moveSpeed = 88f; // 可以从配置或者变量中读取
            // 初始化攻击盒数据
            atkBoxGb.GetComponent<AttackBoxController>().InitialAttackBox(attackBoxSettings, true, direction, moveSpeed);

            GameObject feather = Resources.Load<GameObject>("Feather");
            if (feather != null)
            {
                GameObject Feather = Instantiate(feather);
                Feather.transform.SetParent(atkBoxGb.transform);
                Feather.transform.localPosition = Vector3.zero;
                Feather.transform.localRotation = Quaternion.Euler(0f, 0f, -180f);
            }
            //攻击盒销毁
            StartCoroutine(HideObjectCoroutine(atkBoxGb, attackBoxSettings.hideTime));
        }
    }
    IEnumerator ReturnAtkBoxCoroutine(GameObject gb, float hideTime)
    {
        yield return new WaitForSeconds(hideTime);
        AttackBoxPool.Instance.Release(gb);
    }

    IEnumerator HideObjectCoroutine(GameObject gb, float hideTime)
    {
        yield return new WaitForSeconds(hideTime);
        Destroy(gb);
    }
}

