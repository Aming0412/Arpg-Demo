using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;
using System.Security.Cryptography;

[TaskCategory("Frank/Motion")]
public class ChangeMotion : Action
{
    public MotionState motion;
    private EnemyController EC;
    public bool force;
    public bool debugLog = true;

    public override void OnAwake()
    {
        EC = GetComponent<EnemyController>();
    }

    public override TaskStatus OnUpdate()
    {
        if (EC == null)
        {
            // if (debugLog) Debug.Log($"[BT][{gameObject.name}] ChangeMotion FAIL | EnemyController is null");
            return TaskStatus.Failure;
        }

        MotionState curMotion = EC.GetCurMotion();
        if (curMotion == null)
        {
            // if (debugLog) Debug.Log($"[BT][{gameObject.name}] ChangeMotion FAIL | curMotion is null, target={(motion == null ? "null" : motion.name)}");
            return TaskStatus.Failure;
        }

        if (motion == null)
        {
            // if (debugLog) Debug.Log($"[BT][{gameObject.name}] ChangeMotion FAIL | target motion is null, cur={curMotion.name}");
            return TaskStatus.Failure;
        }

        // if (debugLog)
        // {
        //     // Debug.Log($"[BT][{gameObject.name}] ChangeMotion TRY | cur={curMotion.name}, target={motion.name}, animBool={motion.animBool}, force={force}");
        // }

        bool result = EC.ChangeMotion(motion, force);

        if (result)
        {
            // if (debugLog) Debug.Log($"[BT][{gameObject.name}] ChangeMotion SUCCESS | switched to {motion.name}");
            return TaskStatus.Success;
        }

        // if (debugLog)
        // {
        //     // Debug.Log($"[BT][{gameObject.name}] ChangeMotion FAIL | EnemyController rejected switch to {motion.name} (see EnemyController log for reason)");
        // }
        return TaskStatus.Failure;
    }
}
