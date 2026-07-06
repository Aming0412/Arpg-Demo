using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

public class CheckPlayerRange : Conditional
{
    private EnemyAttack EA;

    // 选择检测类型：0 = 攻击范围内，1 = 侦测范围内（但不在攻击范围内）
    public enum RangeType { Attack, Detection }
    public RangeType rangeType = RangeType.Attack;

    public override void OnStart()
    {
        EA = GetComponent<EnemyAttack>();
    }

    public override TaskStatus OnUpdate()
    {
        if (EA == null || EA.PlayerTransform == null)
        return TaskStatus.Failure;

        float distance = Vector3.Distance(transform.position, EA.PlayerTransform.position);

        switch (rangeType)
        {
            case RangeType.Attack:
            return distance <= EA.AttackRange ? TaskStatus.Success : TaskStatus.Failure;

            case RangeType.Detection:
                return (distance <= EA.DetectionRange && distance > EA.AttackRange)
                ? TaskStatus.Success
                : TaskStatus.Failure;

            default:
                return TaskStatus.Failure;
        }
    }
}
