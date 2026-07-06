using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Timers;
using BehaviorDesigner.Runtime.Tasks;
using Cinemachine;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Android;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.UIElements;

#region 枚举
[Serializable]
public enum MotionType { Idle, Walk, Run, Avoid, Attack, WalkEnd, RunEnd, Hit, Death, Heal, Parry, Recover, Skill, Weak, Finish, WeaponSkill, }
public enum AttackType { S, M, L, XL, XXL, KnockDown, KnockBack,KnockUp, UnParryable, Interrupt, Nothing }
public enum ClawType { Long, Short }
#endregion

#region 配置
[Serializable]
public class EffectSettings
{
    public string effectName;
    public Vector3 effectPos;
    public Vector3 effectRotation;
    public float hideTime;
}

[Serializable]
public class SoundSettings
{
    public string name;//音效名字
    public AudioClip clip;//音效资源
    [Range(0f, 1f)]
    public float Volume = 1f;//音量
    [Range(-3f, 3f)]
    public float Pitch;
}

[Serializable]
public class AttackBoxSettings
{
    public float damage;
    public Vector3 atkBoxPos;
    public Vector3 atkBoxScale;
    public float hitStopDuration = 0.05f;
    public float hitStopTimeScale = 0.05f;
    public float hideTime;
    public AttackType attackType;
}



#endregion

public class PlayerController : MonoBehaviour
{
    #region 引用
    private Animator animator;
    private CharacterController CC;
    private AudioSource audioSource;
    private PlayerHealth PH;
    private PlayerAttack PA;
    private ThirdPersonCam TPC;
    private ThirdPersonMove TPM;
    private MaterialSlotSwitcher MSS;
    private TalentController TC;
    private EnemyController EC;
    // private PlayerDeathUI PDU;
    #endregion

    #region 武器
    [Header("武器")]
    public GameObject[] weapons;
    [Header("蓄力爪")]
    [SerializeField] private float chargeHoldThreshold = 0.2f;
    #endregion

    #region 音效
    [Header("音效")]
    public AudioClip PerfectAvoidClip;
    public AudioClip[] HurtClips;
    #endregion

    #region Motion配置
    [Header("玩家动作")]
    public List<MotionState> motionLists;
    [SerializeField] private MotionState executeEnemyMotion;
    private MotionState curMotion;
    #endregion

    #region 输入
    private PlayerInputActions inputActions;
    #endregion

    #region 状态
    private bool isInvincible = false;
    private bool isInvincible2 = false;
    private bool isInvincible3 = false;
    private bool isPerfectDodge = false;
    private bool isParry = false;
    private bool isSprint;
    private bool isWalking;
    private bool playLeft = true;
    private bool canChainParry = false;
    private bool forceSwitching = false;
    private bool avoidAttack = false;
    private bool canAttackAfterParrySuccess = false;
    private bool isBreak = false;
    private bool ClawAttackHeld;      // 右键是否按住
    private bool isChargingClaw;   // 是否处于蓄力流程中
    private float ClawAttackPressTime;
    private bool isChargeFullAttackActive;
    private bool chargeFullAttackHit;
    private bool isHealing;
    private bool isMove_Healing;

    #endregion

    #region 参数
    private int LAttackIdx = 0;
    private int HAttackIdx = 0;
    private int AvoidIdx = 0;
    private int FeatherIdx = 0;
    private float runSpeed = 4f;
    private float sprintSpeed = 7f;
    private float Speed;
    private float slowMotionFactor = 0.5f;
    // private float InvincibleTime = 0.2f;
    // private float InvincibleTime2 = 0.2f;
    private float BHSSlowMotionFactor = 0.05f;
    private float groundY = 0f; // 设定的地面高度
    private Quaternion fixedRotation;
    private Transform EnemyTransform;
    private const int HealLayerIndex = 1;
    [SerializeField]private float healLayerWeight = 1f;
    #endregion

    #region 动画
    private string[] parrySuccessAnims = { "ParryDeflect_RUP", "ParryDeflect_R", "ParryDeflect_LUP", "ParryDeflect_L" };
    private string[] S_HurtAnims = { "HurtSF", "HurtSL", "HurtSR" };
    private string[] M_HurtAnims = { "HurtMFL", "HurtMFR" };
    private string[] reboundAnims = { "Rebound_R", "Rebound_L" };
    #endregion
    private float avoidSlashTimer = 0f;
    #region 测试
    private PlayerInteract PI;
    #endregion
    void Awake()
    {
        //找敌人
        GameObject Enemy = GameObject.FindGameObjectWithTag("Enemy");
        GameObject camTarget = GameObject.Find("CamTarget");
        if (Enemy != null)
        {
            EnemyTransform = Enemy.transform;
            EC = Enemy.GetComponent<EnemyController>();
        }
        //初始化输入系统
        inputActions = new PlayerInputActions();

        //获取或添加组件
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        animator = GetComponent<Animator>();
        CC = GetComponent<CharacterController>();
        PH = GetComponent<PlayerHealth>();
        PA = GetComponent<PlayerAttack>();
        TPC = GetComponent<ThirdPersonCam>();
        TPM = GetComponent<ThirdPersonMove>();
        MSS = GetComponent<MaterialSlotSwitcher>();
        audioSource = GetComponent<AudioSource>();
        TC = GetComponent<TalentController>();
        PI = GetComponent<PlayerInteract>();
        // PDU = GetComponent<PlayerDeathUI>();
    }
    void Start()
    {
        // ✅ 开局把 motionLists 里的动作全部注册进 MotionManager
        foreach (var motion in motionLists)
        {
            if (motion != null)
                MotionManager.Instance.RegisterMotion(motion);
        }

        ChangeMotion("RunBlend");
    }
    #region Update
    void Update()
    {
        //获取当前动画状态
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);

        if (ClawAttackHeld && Mouse.current != null && Mouse.current.rightButton.wasReleasedThisFrame)
        {
            EndChargeClaw();
        }

        TryEnterChargeClaw();

        if (isHealing && !isMove_Healing && TPM._move != Vector2.zero)
        {
            TransitionInPlaceHealToMoveHeal();
        }

        if (!isChargingClaw && !ClawAttackHeld && TPM._move != Vector2.zero && !isHealing)
        {
            // ChangeMotion(isSprint ? "Sprint" : "RunBlend");
            ChangeMotion(GetLocomotionMotion());
        }

        if (TPM._move == Vector2.zero && curMotion != null)
        {
            isSprint = false;
            isWalking = false;
            if (curMotion.animBool == "Sprint" || curMotion.animBool == "SprintStart")
            {
                curMotion = null;
                ChangeMotion("Idle");
            }
        }

        if (avoidAttack)
        {
            avoidSlashTimer -= Time.deltaTime;
            if (avoidSlashTimer <= 0f)
            {
                avoidAttack = false; // 超过时间窗口自动清掉
            }
        }

        // 检查当前动作是否是闪避类
        if (curMotion != null && curMotion.animBool.Contains("Avoid"))
        {
            if (info.normalizedTime >= 0.2f && !avoidAttack)
            {
                avoidAttack = true;
            }
        }

        // 恢复动画结束检测（移动恢复读 Heal Layer，原地恢复读 Base Layer）
        bool motionEnded = false;
        if (isHealing && curMotion != null && !forceSwitching)
        {
            int healLayer = isMove_Healing ? HealLayerIndex : 0;
            AnimatorStateInfo healInfo = animator.GetCurrentAnimatorStateInfo(healLayer);

            if (healInfo.normalizedTime >= curMotion.endTime &&
                !animator.IsInTransition(healLayer) &&
                !healInfo.loop)
            {
                HealEnd();
                motionEnded = true;
            }
        }
        //动画播放进度检测
        else if (curMotion != null &&
         info.normalizedTime >= curMotion.endTime &&
         !animator.IsInTransition(0) &&
         !info.loop &&
         curMotion.animBool != "Claw_ChargeLoop" &&
         !forceSwitching &&
         !isHealing)
        {
            // if (!PH.IsDead() && (PI == null || !PI.IsSitting()) && curMotion.motionType != MotionType.Death)
            // {
            curMotion = null;
            ChangeMotion("Idle");
            motionEnded = true;
            // }
        }

        if (!motionEnded)
            forceSwitching = false;

        //动作是否面向敌人
        if (GetCurMotion() != null && GetCurMotion().keepLookEnemy && PH.lastAttacker != null)
        {
            Vector3 dir = PH.lastAttacker.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 3f * Time.deltaTime);
            }
        }
    }
    #endregion
    void LateUpdate()
    {
    }

    #region InputAction
    //移动
    // public void OnMove(InputValue value)
    // {
    //     moveInput = value.Get<Vector2>();
    // }
    //攻击
    private void OnSaberAttack()
    {
        ChangeToLAttack();
    }

    //爪子攻击
    public void OnClawAttack(InputValue value)
    {
        if (value.isPressed)
            RegisterClawPress();
        else
            EndChargeClaw();
    }

    public void OnClawAttackStarted()
    {
        RegisterClawPress();
    }

    public void OnClawAttackCanceled()
    {
        EndChargeClaw();
    }
    //羽毛攻击
    public void OnFeather()
    {
        ChangeToFeather();
    }
    //奔跑
    private void OnSprint(InputValue value)
    {
        isSprint = value.isPressed;

        if (TPM._move != Vector2.zero)
            ChangeMotion(GetLocomotionMotion());

    }

    //行走
    private void OnWalk(InputValue value)
    {
        isWalking = value.isPressed;
        if(TPM._move != Vector2.zero)
        {
            ChangeMotion(GetLocomotionMotion());
        }
    }

    //恢复
    public void OnHeal()
    {
        if(!CanStartHeal()) return;

        if (TPM._move != Vector2.zero)
        HealMove();
        else
        HealInPlace();
    }

    bool CanStartHeal()
    {
        if (PH.IsDead()) return false;
        if (isHealing) return false;
        if (IsLAttacking() || IsHAttacking() || IsAvoiding()) return false;
        return true;
    }

    public void HealInPlace()
    {
        isHealing = true;
        isMove_Healing = false;
        animator.SetLayerWeight(HealLayerIndex, 0f);
        ChangeMotion("Healing_InPlace");
    }

    public void HealMove()
    {
        isHealing = true;
        if (!StartMoveHealing(0f))
            isHealing = false;
    }

    void TransitionInPlaceHealToMoveHeal()
    {
        if (!isHealing || isMove_Healing || TPM._move == Vector2.zero) return;

        float healProgress = animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
        StartMoveHealing(healProgress);
    }

    bool StartMoveHealing(float startNormalizedTime)
    {
        MotionState blendMotion = MotionManager.Instance.GetMotion("Healing_Blend");
        if (blendMotion == null)
        {
            Debug.LogWarning("动作未解锁或不存在: Healing_Blend（请加入 motionLists 并确认 animBool 一致）");
            return false;
        }

        isMove_Healing = true;
        isSprint = false;

        ChangeMotion("WalkBlend",true);
        curMotion = blendMotion;
        animator.SetLayerWeight(HealLayerIndex, healLayerWeight);
        animator.CrossFade("Healing_Blend", blendMotion.fadeTime, HealLayerIndex, startNormalizedTime);
        return true;
    }

    void ClearHealingState()
    {
        if (!isHealing) return;

        isHealing = false;
        isMove_Healing = false;

        if (animator.layerCount > HealLayerIndex)
            animator.SetLayerWeight(HealLayerIndex, 0f);
    }

    bool ShouldClearHealingForMotion(MotionState motion, string animBool)
    {
        if (motion.motionType == MotionType.Heal)
            return false;

        // 边走边恢复内部步骤：Base 切 WalkBlend 时不打断
        if (animBool == "WalkBlend" && isHealing)
            return false;

        return true;
    }

    public void AbortHeal()
    {
        if (!isHealing) return;

        ClearHealingState();
        curMotion = null;
        ChangeMotion(TPM._move == Vector2.zero ? "Idle" : GetLocomotionMotion());
    }

    public void HealEnd()
    {
        ClearHealingState();
        curMotion = null;
        ChangeMotion(TPM._move == Vector2.zero ? "Idle" : GetLocomotionMotion());
    }

    //偏转
    private void OnParry()
    {
        ActivateWeapons();
        if (isParry && canChainParry)
        {
            PlayParryAnim();
            canChainParry = false; // 防止无限衔接
        }
        else
        {
            PlayParryAnim();
            isParry = true;
        }
    }
    // 闪避
    private void OnAvoid()
    {
        ChangeToAvoid();
    }

    #endregion

    #region Parry
    public void ParrySettings(AttackBoxSettings atkBox)
    {
        MSS.Hide();
        ActivateWeapons();
        ParryStopTime();

        int randIndex = UnityEngine.Random.Range(0, parrySuccessAnims.Length);
        switch (atkBox.attackType)
        {

            case AttackType.KnockUp:
                CameraShakeCinemachine.Instance.Shake(5f, 0.8f);
                ChangeMotion("ParryDeflect_Large", true);
                break;

            case AttackType.KnockBack:
                CameraShakeCinemachine.Instance.Shake(5f, 0.8f);
                ChangeMotion("ParryDeflect_Large", true);
                break;

            default:
                CameraShakeCinemachine.Instance.Shake(5f, 0.6f);
                ChangeMotion(parrySuccessAnims[randIndex], true);
                CC.Move(-transform.forward * 1f);
                break;
        }
        canChainParry = true;
        isParry = true;
        canAttackAfterParrySuccess = true;
    }

    private void PlayParryAnim()
    {
        if (playLeft)
            ChangeMotion("Parry_L");
        else
            ChangeMotion("Parry_R");

        playLeft = !playLeft;
    }

    //格挡顿帧
    public void ParryStopTime()
    {
        Time.timeScale = slowMotionFactor;
        StartCoroutine(HitStopCoroutine());
    }
    //顿帧携程
    IEnumerator HitStopCoroutine()
    {
        Time.timeScale = BHSSlowMotionFactor;
        yield return new WaitForSecondsRealtime(0.05f);
        Time.timeScale = 1f;
    }
    #endregion

    #region Avoid
    public void ChangeToAvoid()
    {
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);

        if (EC != null && EC.IsBreakable() && TC.HasTalent("蹬跳1"))
        {
            if (TPM._move.y > 0.5f)
            {
                ChangeMotion("Jump", true);
                CameraShakeCinemachine.Instance.Shake(2f, 0.1f);
            }
        }

        string direction = "F";//方向区分
        if (TPC.m_lock)
        {
            if (TPM._move.y > 0.5f)
                direction = "F";
            else if (TPM._move.x < -0.5f)
                direction = "L";
            else if (TPM._move.x > 0.5f)
                direction = "R";
            else
                direction = "B";
        }


        if ((info.IsName("GetUp_B") ||
       info.IsName("KnockDown") ||
       info.IsName("KnockBackF")) &&
       info.normalizedTime >= 0.2f)
        {
            string Recvmotion = "QuicklyRecoverUp_B";
            if (TPC.m_lock)
            {
                if (TPM._move.y > 0.5f)
                    Recvmotion = "QuicklyRecoverUp_F";
                else if (TPM._move.x < -0.5f)
                    Recvmotion = "QuicklyRecoverUp_L";
                else if (TPM._move.x > 0.5f)
                    Recvmotion = "QuicklyRecoverUp_R";
                else
                    Recvmotion = "QuicklyRecoverUp_B";
            }
            ChangeMotion(Recvmotion);
        }



        string avoidPrefix = GetAvoidPrefix();
        string motion = avoidPrefix + "_" + direction;//组合

        if (!IsAvoiding())
        {
            ChangeMotion(motion);
            AvoidIdx++;
            return;
        }

        if (info.normalizedTime >= GetCurMotion().avoidEndTime)
        {
            ChangeMotion(motion + AvoidIdx, true);
        }
    }

    private string GetAvoidPrefix()
    {
        if (AvoidIdx == 0)
            return "Avoid";

        if (TC != null)
        {
            if (TC.HasTalent("短促闪避1"))
                return "AvoidShort";
            if (TC.HasTalent("超长闪避1"))
                return "AvoidLong";
        }

        return "Avoid";
    }
    //完美闪避
    public void PerfectDodge()
    {
        audioSource.PlayOneShot(PerfectAvoidClip, 0.5f);
        isPerfectDodge = true;
    }
    #endregion

    #region Hit
    public void FaceAttacker(Transform attacker)
    {
        if (attacker == null) return;

        Vector3 dir = attacker.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.LookRotation(dir);
    }

    public void GetHit(AttackBoxSettings atkBox)
    {
        if (PH.IsDead()) return;
        FaceAttacker(PH.lastAttacker);
        MSS.Hide();
        int Index = UnityEngine.Random.Range(0, S_HurtAnims.Length);
        int Index2 = UnityEngine.Random.Range(0, M_HurtAnims.Length);
        int Index3 = UnityEngine.Random.Range(0, HurtClips.Length);
        CameraShakeCinemachine.Instance.Shake(3f, 0.3f);
        audioSource.PlayOneShot(HurtClips[Index3], 0.3f);

        switch (atkBox.attackType)
        {
            case AttackType.S:
                ChangeMotion(S_HurtAnims[Index]);
                break;

            case AttackType.M:
                ChangeMotion(M_HurtAnims[Index2]);
                break;

            case AttackType.L:
                ChangeMotion("HurtLF");
                break;

            case AttackType.XL:
                ChangeMotion("HurtXLF");
                break;

            case AttackType.XXL:
                ChangeMotion("FallDown");
                break;

            case AttackType.KnockUp:
                ChangeMotion("FallDown");
                break;

            case AttackType.KnockDown:
                ChangeMotion("KnockDown");
                break;

            case AttackType.KnockBack:
                ChangeMotion("KnockBackF");
                break;
        }
    }
    #endregion

    #region Rebound
    public string GetRandomReboundAnim()
    {
        if (reboundAnims == null || reboundAnims.Length == 0)
            return "Rebound_R";

        int index = UnityEngine.Random.Range(0, reboundAnims.Length);
        return reboundAnims[index];
    }
    #endregion

    #region Death
    public void Death()
    {
        Manager.Instance.StartFreezeTime(1f, 0.4f);
        ChangeMotion("Death", true);
        // PDU.ShowDeathPanel();
    }
    #endregion

    #region Execute
    public void ExecuteEnemy()
    {
        if (executeEnemyMotion == null) return;

        ChangeMotion(executeEnemyMotion.animBool, true);
    }

    public void AlignForExecution(Vector3 position, Quaternion rotation)
    {
        bool controllerEnabled = CC != null && CC.enabled;
        if (controllerEnabled)
        {
            CC.enabled = false;
        }

        transform.SetPositionAndRotation(position, rotation);

        if (controllerEnabled)
        {
            CC.enabled = true;
        }
    }
    #endregion


    #region SaberAttack
    public void ChangeToLAttack()
    {

        string avoidAttackPrefix = GetAvoidAttackPrefix();
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);

     
        if (canAttackAfterParrySuccess && IsParrySuccessMotion())
        {
            canAttackAfterParrySuccess = false;
            canChainParry = false;
            isParry = false;
            ChangeMotion("LAttack", true);
            return;
        }

        if (!IsLAttacking())
        {
            if (info.IsName("Jump") && info.normalizedTime >= 0.5f)
            {
                ChangeMotion("Fall_Attack", true);
                return;
            }

            if (avoidAttack && !string.IsNullOrEmpty(avoidAttackPrefix))
            {
                ChangeMotion(avoidAttackPrefix, true);
                avoidAttack = false;
                return;
            }

            if (IsSprint() && TPM._move != Vector2.zero)
            {
                isSprint = false;
                ChangeMotion("SprintAttack");
                return;
            }

            ChangeMotion("LAttack");
            return;
        }

        if (info.normalizedTime >= GetCurMotion().comboEndTime)
        {
            LAttackIdx++;
            ChangeMotion("LAttack" + LAttackIdx, true);
        }
    }


    public string GetAvoidAttackPrefix()
    {
        if (TC != null)
        {
            if (TC.HasTalent("闪避刺击1"))
                return "AvoidStab1";
            if (TC.HasTalent("闪避挥砍1"))
                return "AvoidSlash1";
        }

        return "";
    }

    public void AbleAvoidAttack()
    {
        avoidAttack = true;
    }
    #endregion

    #region ClawAttack

    private void RegisterClawPress()
    {
        if (ClawAttackHeld) return;

        ClawAttackHeld = true;
        ClawAttackPressTime = Time.time;
    }

    private void TryEnterChargeClaw()
    {
        if (IsLAttacking()) return;   // 左键剑击
        if (IsHAttacking()) return;
        if (!ClawAttackHeld || isChargingClaw) return;
        if (Time.time - ClawAttackPressTime < chargeHoldThreshold) return;

        EnterChargeClaw();
    }

    private void EnterChargeClaw()
    {
        if (isChargingClaw) return;

        isChargingClaw = true;
        ChangeMotionForce("Claw_ChargeStart");
    }

    private void EndChargeClaw()
    {
        if (!ClawAttackHeld && !isChargingClaw) return;

        ClawAttackHeld = false;

        if (!isChargingClaw)
        {
            ChangeToHAttack();
            return;
        }

        ReleaseChargeClaw();
    }

    private void ReleaseChargeClaw()
    {
        if (!isChargingClaw) return;
        isChargingClaw = false;//先清除标志，防止后续动画事件误触发

        if (IsChargeLoopActive())
        {
            ChangeMotionForce("Claw_ChargeFullAttack");
        }
        else
        {
            HAttackIdx = 0;
            ChangeMotionForce(GetChargeCancelClawMotion());
        }
    }

    private string GetChargeCancelClawMotion()
    {
        string prefix = GetClawPrefix();

        if (prefix == "ClawLong")
            return "ClawLong_Strike";

        return prefix;
    }

    private bool IsChargeLoopActive()
    {
        if (GetCurMotion()?.animBool == "Claw_ChargeLoop") return true;

        AnimatorStateInfo currentInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (currentInfo.IsName("Claw_ChargeLoop")) return true;

        if (!animator.IsInTransition(0)) return false;

        AnimatorStateInfo nextInfo = animator.GetNextAnimatorStateInfo(0);
        return nextInfo.IsName("Claw_ChargeLoop");
    }

    public void OnChargeFullAttackHit()
    {
        // if (!isChargeFullAttackActive || chargeFullAttackHit) return;
        // chargeFullAttackHit = true;
        // isChargeFullAttackActive = false;
        ChangeMotion("Claw_PlunderAttack", true);
    }

    public void ChangeToHAttack()
    {
        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        string clawPrefix = GetClawPrefix();

        if (info.IsName("Jump") && info.normalizedTime >= 0.5f)
        {
            ChangeMotion("RavenAttack_Loop", true);
        }

        if (!IsHAttacking())
        {
            ChangeMotion(clawPrefix);
            return;
        }

        if (info.normalizedTime >= GetCurMotion().comboEndTime)
        {
            HAttackIdx++;
            ChangeMotion(clawPrefix + HAttackIdx, true);
        }
    }

    private string GetClawPrefix()
    {
        if (TC != null)
        {
            if (TC.HasTalent("短爪1"))
                return "ClawShort";
            if (TC.HasTalent("长爪1"))
                return "ClawLong";
        }

        return "ClawLong"; // 没有解锁任何爪天赋时的默认动作
    }
    #endregion

    #region Feather
    public void ChangeToFeather()
    {
        string featherPrefix = GetFeatherPrefix();

        if (!IsFeathering())
        {
            ChangeMotion(featherPrefix);
            return;
        }

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.normalizedTime >= GetCurMotion().comboEndTime)
        {
            FeatherIdx++;
            ChangeMotion("Feather" + FeatherIdx, true);
        }
    }

    public string GetFeatherPrefix()
    {
        if (TC.HasTalent("拦截翼"))
        {
            return "WingsParry";
        }
        else
        {
            return "Feather";
        }
    }
    #endregion

    #region Invincibility Frame
    //无敌帧1
    public void Invincibility(float InvincibleTime)
    {
        if (!isInvincible)
        {
            StartCoroutine(InvincibilityCoroutine(InvincibleTime));
        }
    }
    //无敌帧携程
    private IEnumerator InvincibilityCoroutine(float InvincibleTime)
    {
        isInvincible = true;
        yield return new WaitForSecondsRealtime(InvincibleTime);
        isInvincible = false;
    }
    //无敌帧2
    public void Invincibility2(float InvincibleTime2)
    {
        if (!isInvincible2)
        {
            StartCoroutine(Invincibility2Coroutine(InvincibleTime2));
        }
    }

    private IEnumerator Invincibility2Coroutine(float InvincibleTime2)
    {
        isInvincible2 = true;
        yield return new WaitForSecondsRealtime(InvincibleTime2);
        isInvincible2 = false;
    }

    public void Invincibility3(float InvincibleTime3)
    {
        if (!isInvincible3)
        {
            StartCoroutine(Invincibility3Coroutine(InvincibleTime3));
        }
    }

    private IEnumerator Invincibility3Coroutine(float InvincibleTime3)
    {
        isInvincible3 = true;
        yield return new WaitForSecondsRealtime(InvincibleTime3);
        isInvincible3 = false;
    }
    #endregion

    #region Change
    public void ChangeMotion(string animBool, bool force = false)
    {
        //MotionState motion = GetMotion(animBool); // 根据动画名称获取对应的运动状态（MotionState）。
        //从MotionManager获取动作（确保是已经注册的，未解锁返回null）
        MotionState motion = MotionManager.Instance.GetMotion(animBool);

        if (motion == null)
        {
            Debug.LogWarning($"动作未解锁或不存在:{animBool}");
            return;
        }

        if (curMotion == motion && !motion.stopSelf) return;

        if (!force && curMotion != null && motion.priority <= curMotion.priority) return;

        if (isHealing && ShouldClearHealingForMotion(motion, animBool))
            ClearHealingState();

        if (force) forceSwitching = true;

        animator.CrossFade(animBool, motion.fadeTime, 0, 0f);

        curMotion = motion;
        // Debug.Log($"切换动作:{motion.name}");

        animator.applyRootMotion = motion.ApplyRM;

        MotionChangeCallback();
    }
    #endregion

    public MotionState GetMotion(string name)// 根据动画名称获取对应的运动状态（MotionState）。
    {
        MotionState motion = null;

        foreach (var item in motionLists)// 遍历当前的动作列表，找到对应名称的运动状态。
        {
            if (item.animBool == name)
            {
                motion = item;
            }
        }
        return motion;
    }

    #region CallBack
    void MotionChangeCallback()// 动作切换后的回调函数，重置相关状态。
    {
        if (!IsLAttacking())
        {
            LAttackIdx = 0;
        }

        if (!IsHAttacking())
        {
            HAttackIdx = 0;
        }

        if (!IsAvoiding())
        {
            AvoidIdx = 0;
        }

        if (!IsFeathering())
        {
            FeatherIdx = 0;
        }

        // isBreak = false;
        // AbortHeal();

        if (!IsParrySuccessMotion())
        {
            canAttackAfterParrySuccess = false;
        }

        if (!IsChargingClaw()) isChargingClaw = false;


    }
    #endregion

    #region Encapsulation
    public void ChangeMotionForce(string name)// 强制切换到指定的动画。
    {
        ChangeMotion(name, true);
    }

    public void ChargeMotionChain(string nextMotion)
    {
        if (!isChargingClaw || !ClawAttackHeld) return;
        ChangeMotionForce(nextMotion);
    }

    private string GetLocomotionMotion()
    {
        if(isSprint) return "Sprint";
        if(isWalking) return "WalkBlend";
        return "RunBlend";
    }
    
    public bool IsLAttacking()//判断是否在攻击
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("Attack") ||
        curMotion.animBool.Contains("AvoidStab") ||
        curMotion.animBool.Contains("AvoidSlash");
    }

    public bool IsHAttacking()//判断是否在爪子
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("Claw") &&
        !curMotion.animBool.Contains("Claw_Charge");
    }

    public bool IsAvoiding()//判断是否在闪避
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("Avoid");
    }

    public bool IsFeathering()//判断是否在羽毛
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("Feather");
    }

    private bool IsParrySuccessMotion()
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("ParryDeflect");
    }

    public bool IsChargeFullAttackActive()
    {
        return isChargeFullAttackActive;
    }

    public MotionState GetCurMotion()//获取curMotion
    {
        return curMotion;
    }



    public bool IsInvincible() => isInvincible;
    public bool IsInvincible2() => isInvincible2;
    public bool IsInvincible3() => isInvincible3;
    public bool IsPerfectDodge() => isPerfectDodge;
    public bool IsParry() => isParry;
    public bool IsSprint() => isSprint;
    public bool IsWalking() => isWalking;
    public bool IsBreak() => isBreak;
    public bool IsChargingClaw() => isChargingClaw;
    public bool IsHealing() => isHealing;
    public bool IsMoveHealing() => isMove_Healing;

    #endregion

    #region CreateEffect
    public void CreateEffect(int effectIndex)
    {
        if (curMotion == null || effectIndex < 0 || effectIndex >= curMotion.effectSettings.Length) return;
        EffectSettings effectSettings = curMotion.effectSettings[effectIndex];

        GameObject effectPrefab = Resources.Load<GameObject>("BattleVFX/" + effectSettings.effectName);
        GameObject effectGb = Instantiate(effectPrefab, transform.position + effectSettings.effectPos, Quaternion.identity);

        effectGb.transform.SetParent(transform);
        effectGb.transform.localEulerAngles = effectSettings.effectRotation;
        effectGb.transform.localPosition = effectSettings.effectPos;
        effectGb.transform.SetParent(null);

        StartCoroutine(HideObjectCoroutine(effectGb, effectSettings.hideTime));

    }
    IEnumerator HideObjectCoroutine(GameObject gb, float hideTime)
    {
        yield return new WaitForSeconds(hideTime);
        Destroy(gb);
    }
    #endregion

    #region CreateSound
    public void CreateSound(int soundIndex)
    {
        if (curMotion == null || soundIndex < 0 || soundIndex >= curMotion.soundSettings.Length) return;

        SoundSettings soundSettings = curMotion.soundSettings[soundIndex];

        if (soundSettings.clip == null) return;

        audioSource.pitch = soundSettings.Pitch;
        audioSource.PlayOneShot(soundSettings.clip, soundSettings.Volume);
    }

    #endregion

    #region WeaponActive
    public void ActivateWeapons()
    {
        foreach (GameObject weapon in weapons)
        {
            if (weapon != null)
                weapon.SetActive(true);
        }
    }

    public void HideWeapons()
    {
        foreach (GameObject weapon in weapons)
        {
            if (weapon != null)
                weapon.SetActive(false);
        }
    }
    #endregion
}