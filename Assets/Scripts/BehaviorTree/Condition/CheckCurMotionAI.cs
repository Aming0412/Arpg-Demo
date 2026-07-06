using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;
using System.Collections.Generic;

[TaskCategory("Frank/Motion")]
public class CheckCurMotionAI : Conditional
{
    public List<MotionState> motionStates;
    private EnemyController EC;

    public override void OnAwake()
    {
        EC = GetComponent<EnemyController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (EC == null)
            return TaskStatus.Failure;

        MotionState curMotion = EC.GetCurMotion();
        if (curMotion == null || motionStates == null || motionStates.Count == 0)
            return TaskStatus.Failure;

        foreach (MotionState motionState in motionStates)
        {
            if (motionState != null && curMotion == motionState)
                return TaskStatus.Success;
        }

        return TaskStatus.Failure;
    }
}
