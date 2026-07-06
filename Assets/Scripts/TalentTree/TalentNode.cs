using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 一个天赋对应解锁一个动作
/// </summary>
[CreateAssetMenu(menuName = "Talent/TalentNode")]
public class TalentNode : ScriptableObject
{
    [Header("天赋名称")]
    public string talentName;
    [TextArea]
    public string description;

    [Header("前置天赋")]
    public List<TalentNode> requiredNodes;

    [Header("解锁后获得的动作(可多个)")]
    public List<MotionState> motionsToUnlock = new List<MotionState>();
    public bool unlocked;
    public bool isBaseTalent;
}
