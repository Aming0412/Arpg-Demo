using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

/// <summary>
/// 专门管理“哪些动作可用”
/// </summary>
public class MotionManager : MonoBehaviour
{
    public static MotionManager Instance { get; private set; }
    private Dictionary<string, MotionState> motions = new Dictionary<string, MotionState>();

    private void Awake()
    {
        Instance = this;
    }

    //注册一个动作
    public void RegisterMotion(MotionState motion)
    {
        if (motion == null) return;

        if (!motions.ContainsKey(motion.animBool))
        {
            motions.Add(motion.animBool, motion);
            // Debug.Log($"注册动作:{motion.animBool}");
        }
    }

    public void UnregisterMotion(MotionState motion)
    {
        if (motion == null) return;

        if (motions.ContainsKey(motion.animBool))
        {
            motions.Remove(motion.animBool);
            // Debug.Log($"移除动作:{motion.animBool}");
        }
    }
    //获取动作
    public MotionState GetMotion(string animBool)
    {
        motions.TryGetValue(animBool, out var motion);
        return motion;
    }


}
