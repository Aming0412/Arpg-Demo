using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;

// 单个动作的数据配置
[CreateAssetMenu(menuName = "Motions/Create Single Motion")]
[Serializable]
public class MotionState : ScriptableObject
{
    // ================== 基础信息 ==================
    [TabGroup("Base Info")]
    [Tooltip("动画参数名 (Animator Bool 或 Trigger)")]
    public string animBool;

    [TabGroup("Base Info")]
    [Tooltip("动作类型 (如 攻击 / 闪避 / 技能)")]
    public MotionType motionType;


    // ================== 时间控制 ==================
    [TabGroup("Timing")]
    [Tooltip("动画结束进度 (0 ~ 1)")]
    public float endTime = 0.99f;

    [TabGroup("Timing")]
    [Tooltip("动画过渡时间 (CrossFade)")]
    public float fadeTime = 0.1f;

    [TabGroup("Timing")]
    [Tooltip("连击输入截止时间 (0 ~ 1)")]
    public float comboEndTime = 0.5f;
    
    [TabGroup("Timing")]
    [Tooltip("闪避输入截止时间 (0 ~ 1)")]
    public float avoidEndTime = 0.5f;



    // ================== 逻辑控制 ==================
    [TabGroup("Logic")]
    [Tooltip("优先级 (高优先级可打断低优先级动作)")]
    public int priority = 0;

    [TabGroup("Logic")]
    [Tooltip("是否自动终止自身动作")]
    public bool stopSelf = false;

    [TabGroup("Logic")]
    [Tooltip("是否必须完整播放动作 (true = 不可中途打断)")]
    public bool fullProcess = false;

    [TabGroup("Logic")]
    [Tooltip("是否始终面向玩家 (用于敌人AI)")]
    public bool keepLookPlayer = false;

    [TabGroup("Logic")]
    [Tooltip("是否始终面向敌人 (用于玩家锁定)")]
    public bool keepLookEnemy = false;
    [TabGroup("Logic")]
    [Tooltip("是否允许旋转")]
    public bool allowRotate = false;
    [TabGroup("Logic")]
    [Tooltip("是否使用RM")]
    public bool ApplyRM;



    // ================== 扩展配置 ==================
    [TabGroup("Effects")]
    [Tooltip("特效配置")]
    public EffectSettings[] effectSettings;

    [TabGroup("AttackBox")]
    [Tooltip("攻击碰撞盒配置")]
    public AttackBoxSettings[] atkBoxSettings;

    [TabGroup("Sound")]
    [Tooltip("音效配置")]
    public SoundSettings[] soundSettings;

    // [TabGroup("Skill")]
    // [Tooltip("技能配置")]
    // public Skillmotions[] skills; 
}
