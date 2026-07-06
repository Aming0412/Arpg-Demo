using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Frank/Motion")]
public class CheckDistanceFromPlayer : Conditional
{
    private EnemyAttack EA;
    private EnemyHealth EH;
    public float distMin;
    public float distMax;
    public bool debugLog = true;

    public override void OnStart()
    {
        EA = GetComponent<EnemyAttack>();
        EH = GetComponent<EnemyHealth>();
    }

    public override TaskStatus OnUpdate()
    {
        if (EA == null || EA.PlayerTransform == null)
            return TaskStatus.Failure;

        if (EH == null || EH.IsDead())
            return TaskStatus.Failure;

        float distance = Vector3.Distance(transform.position, EA.PlayerTransform.position);

        if (distance > distMin && distance <= distMax)
        {
            return TaskStatus.Success;
        }

        // if (debugLog)
        // {
        //     Debug.Log($"[BT][{gameObject.name}] CheckDistanceFromPlayer FAIL | dist={distance:F2}, need ({distMin}, {distMax}]");
        // }
        return TaskStatus.Failure;
    }
}
