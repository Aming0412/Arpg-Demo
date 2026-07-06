using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;
using System.Security.Cryptography;
using System.Collections.Generic;

[TaskCategory("Frank/Motion")]
public class ChangeRandomMotion : Action
{
    public List<MotionState> motions;
    private EnemyController EC;

    [UnityEngine.Tooltip("攻击冷却时间（秒）")]
    public float attackCooldown;
    private float lastAttackTime = -Mathf.Infinity; // 上次攻击时间

    public override void OnAwake()
    {
        EC = GetComponent<EnemyController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (EC.GetCurMotion() == null)//获取当前正在执行的动作
        {
            return TaskStatus.Failure;
        }

        if (motions == null || motions.Count <= 0)//motions是一个 List<MotionState>，包含可能执行的动作
        {
            return TaskStatus.Failure;
        }

        // 检查是否到达冷却时间
        if (Time.time - lastAttackTime < attackCooldown)
        {
            return TaskStatus.Failure; // 冷却中，不切换动作
        }

        //随机获取动作
        MotionState randMotion = Manager.Instance.GetFromListRandom(motions);

        bool result = EC.ChangeMotion(randMotion);//切换到某一动作

        if (result)
        {
            lastAttackTime = Time.time; // 更新冷却时间
            return TaskStatus.Success;
        }
        else
        {
            return TaskStatus.Failure;
        }
    }
}
