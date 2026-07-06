using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState { Normal, Weak, Death }

public class EnemyController : MonoBehaviour
{
    [Header("关联组件")]
    protected PlayerController PC;
    public List<MotionState> m_motionList;
    protected AudioSource audioSource;
    protected CharacterController CC;
    public AudioClip[] HurtClips;

    [Header("Base Motion")]
    [SerializeField] protected MotionState defaultIdleMotion;
    [SerializeField] protected MotionState walkForwardMotion;
    [SerializeField] protected MotionState walkBackwardMotion;
    [SerializeField] protected float moveSpeed = 2f;

    [Header("Hit Motion")]
    [SerializeField] protected MotionState[] smallHitMotions;
    [SerializeField] protected MotionState[] mediumHitMotions;
    [SerializeField] protected MotionState[] largeHitMotions;
    [SerializeField] protected MotionState[] interruptHitMotions;
    [SerializeField] protected float hitKnockBackDistance = 0.3f;

    [Header("Parry Motion")]
    [SerializeField] protected MotionState[] parryMotions;

    [Header("Weak Motion")]
    [SerializeField] protected MotionState weakMotion;

    [Header("Finish Motion")]
    [SerializeField] protected MotionState finishMotion;
    [SerializeField] protected float deathDestroyDelay = 3f;

    // [Header("Execution Align")]
    // [SerializeField] private Transform executionPoint;
    // [SerializeField] private float fallbackExecutionDistance = 2f;

    protected Animator m_anim;
    protected EnemyAttack EA;
    protected EnemyHealth EH;
    protected GameObject m_player;
    protected MotionState curMotion;
    private bool isInvincible = false;
    protected bool m_animEnd = false;
    private bool isBreakable = false;
    [SerializeField] private float groundY = 0f; // 设定的地面高度
    [SerializeField] private float InvincibleTime = 0.2f;

    protected virtual void Start()
    {
        m_player = GameObject.FindGameObjectWithTag("Player");
        m_anim = GetComponent<Animator>();
        EA = GetComponent<EnemyAttack>();
        EH = GetComponent<EnemyHealth>();
        CC = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        if (m_player != null)
        {
            PC = m_player.GetComponent<PlayerController>();
        }

        if (defaultIdleMotion != null)
        {
            ChangeMotion(defaultIdleMotion);
        }
    }

    protected virtual void Update()
    {
        // if(EH.IsDead()) return;

        //只保留 Y 轴旋转，避免角色倾斜
        Vector3 euler = transform.eulerAngles;
        transform.rotation = Quaternion.Euler(0, euler.y, 0);

        AnimatorStateInfo info = m_anim.GetCurrentAnimatorStateInfo(0);
        Vector3 moveDir = Vector3.zero;

        if (walkForwardMotion != null && info.IsName(walkForwardMotion.animBool))
        {
            moveDir = transform.forward * moveSpeed;
        }

        if (walkBackwardMotion != null && info.IsName(walkBackwardMotion.animBool))
        {
            moveDir = -transform.forward * moveSpeed;
        }

        if (CC != null)
        {
            CC.Move(moveDir * Time.deltaTime);
        }

        // 当前动画播放结束时处理
        if (curMotion != null &&
        info.normalizedTime >= curMotion.endTime &&
        !m_anim.IsInTransition(0) &&
        !info.loop)
        {
            m_animEnd = true;
            OnAnimationPlayEnd();
        }

        //HardHit动画快结束时且未被标记为受击，切换到GetUp动画
        // if (info.IsName("HardHit") && info.normalizedTime >= 0.99f && !IsHit)
        // {
        //     ChangeMotion("GetUp");
        // }

        // 保持面向玩家（如果当前动作需要）
        if (m_player != null && GetCurMotion() != null && GetCurMotion().keepLookPlayer)
        {
            Vector3 lookDir = m_player.transform.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }
    }

    protected virtual void LateUpdate()
    {
        //锁定Y轴，保持地面高度
        Vector3 pos = transform.position;
        pos.y = groundY;
        transform.position = pos;
    }

    protected virtual void OnAnimationPlayEnd()
    {
        if (defaultIdleMotion != null)
        {
            ChangeMotion(defaultIdleMotion);
        }
    }

    #region GetHit
    public virtual void GetHit(AttackBoxSettings atkBox)
    {
        if (IsDead()) return;

        PlayRandomHurtSound();
        CameraShakeCinemachine.Instance.Shake(2f, 0.1f);

        switch (atkBox.attackType)
        {
            case AttackType.S:
                if (IsCurrentMotionType(MotionType.Attack)) return;
                ChangeRandomMotion(smallHitMotions);
                KnockBack(hitKnockBackDistance);
                break;

            case AttackType.M:
                if (IsCurrentMotionType(MotionType.Attack)) return;
                ChangeRandomMotion(mediumHitMotions);
                KnockBack(hitKnockBackDistance);
                break;

            case AttackType.L:
                ChangeRandomMotion(largeHitMotions);
                KnockBack(hitKnockBackDistance);
                break;

            case AttackType.Interrupt:
                if (IsBreakable())
                {
                    ChangeRandomMotion(interruptHitMotions);
                    Manager.Instance.StartFreezeTime(0.8f, 0.3f);
                }
                break;
        }
    }
    #endregion


    #region Parry
    public virtual void Parry()
    {
        if (IsCurrentMotionType(MotionType.Attack) || IsDead()) return;

        Manager.Instance.HitStop(0.3f, 0.3f);
        CameraShakeCinemachine.Instance.Shake(3f, 0.3f);

        ChangeRandomMotion(parryMotions);
        PlayPlayerRebound();
    }
    #endregion

    #region Weak
    public virtual void Weak()
    {
        if (IsDead()) return;

        ChangeMotion(weakMotion, true);
    }
    #endregion

    #region Execute
    public virtual void Execute()
    {
        Finish();
    }
    #endregion

    #region Death
    public virtual void Death()
    {
        Finish();
    }
    #endregion

    protected virtual void Finish()
    {
        if (finishMotion != null)
        {
            ChangeMotion(finishMotion, true);
        }

        // Manager.Instance.StartFreezeTime(0.5f, 0.4f);
        // Destroy(gameObject, deathDestroyDelay);
    }

    // public virtual void AlignPlayerForExecution(PlayerController player)
    // {
    //     if (player == null) return;

    //     if (executionPoint != null)
    //     {
    //         player.AlignForExecution(executionPoint.position, executionPoint.rotation);
    //         return;
    //     }

    //     Vector3 targetPosition = transform.position - transform.forward * fallbackExecutionDistance;
    //     targetPosition.y = player.transform.position.y;

    //     Vector3 lookDirection = transform.position - targetPosition;
    //     lookDirection.y = 0f;
    //     Quaternion targetRotation = lookDirection.sqrMagnitude > 0.001f
    //         ? Quaternion.LookRotation(lookDirection)
    //         : player.transform.rotation;

    //     player.AlignForExecution(targetPosition, targetRotation);
    // }


    #region ChangeMotion
    public bool ChangeMotion(string animBool, bool force = false)
    {
        // 1. 获取对应的动作数据（MotionState），MotionState 里通常保存了动画名、优先级、淡入时间等信息
        MotionState motion = GetMotion(animBool);

        return ChangeMotion(motion, force);
    }

    public bool ChangeMotion(MotionState motion, bool force = false)
    {
        if (motion == null)
        {
            return false;
        }

        if (string.IsNullOrEmpty(motion.animBool))
        {
            return false;
        }

        if (curMotion == motion)
        {
            if (!motion.stopSelf) return true;
        }

        // if (curMotion != null && curMotion.animBool.Contains("Attack"))
        // {
        //     return false;
        // }

        // force：无视优先级；否则低优先级需 animEnd，同优先级也需 animEnd
        if (!force && curMotion != null)
        {
            if (motion.priority < curMotion.priority)
            {
                if (!m_animEnd)
                {
                    return false;
                }
            }
            else if (motion.priority == curMotion.priority && !m_animEnd)
            {
                return false;
            }
        }
        // Debug.Log("Enemy Change Motion To : " + motion.name);

        m_anim.CrossFade(motion.animBool, motion.fadeTime, 0, 0f);

        curMotion = motion;

        m_animEnd = !motion.fullProcess;

        return true;
    }

    //无敌帧
    public void Invincibility()
    {
        if (!isInvincible)
        {
            StartCoroutine(InvincibilityCoroutine());
        }
    }
    //无敌帧携程
    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSecondsRealtime(InvincibleTime);
        isInvincible = false;
    }

    // public void BreakableWindow()
    // {
    //     print("is in breakable!!!");
    //     if (!isBreakable)
    //     {
    //         StartCoroutine(BreakableTimeCoroutine());
    //     }
    // }

    // private IEnumerator BreakableTimeCoroutine()
    // {
    //     isBreakable = true;
    //     yield return new WaitForSecondsRealtime(breakableTime);
    //     isBreakable = false;
    // }

    public void ChangeMotionForce(string name)
    {
        ChangeMotion(name, true);
    }
    #endregion

    protected bool IsDead()
    {
        return EH != null && EH.IsDead();
    }

    protected bool IsCurrentMotionType(MotionType motionType)
    {
        return curMotion != null && curMotion.motionType == motionType;
    }

    protected void PlayRandomHurtSound()
    {
        if (audioSource == null || HurtClips == null || HurtClips.Length == 0) return;

        int randIndex = UnityEngine.Random.Range(0, HurtClips.Length);
        audioSource.PlayOneShot(HurtClips[randIndex], 0.2f);
    }

    protected bool ChangeRandomMotion(MotionState[] motions, bool force = true)
    {
        if (motions == null || motions.Length == 0) return false;

        int index = UnityEngine.Random.Range(0, motions.Length);
        return ChangeMotion(motions[index], force);
    }

    protected void KnockBack(float distance)
    {
        if (CC == null) return;

        CC.Move(-transform.forward * distance);
    }

    protected void PlayPlayerRebound()
    {
        if (PC == null) return;

        string reboundAnim = PC.GetRandomReboundAnim();
        PC.ChangeMotion(reboundAnim, true);
    }

    public MotionState GetMotion(string name)
    {
        foreach (var item in m_motionList)
        {
            if (item.animBool == name)
            {
                return item;
            }
        }
        return null;
    }

    public bool IsAttacking()
    {
        if (curMotion == null) return false;
        return curMotion.animBool.Contains("Attack");
    }

    public bool IsInvincible() => isInvincible;
    public bool IsBreakable() => isBreakable;

    public MotionState GetCurMotion()
    {
        return curMotion;
    }

    #region CreateEffect
    public void CreateEffect(int effectIndex)
    {
        if (curMotion == null || effectIndex < 0 || effectIndex >= curMotion.effectSettings.Length) return;

        EffectSettings effectSettings = curMotion.effectSettings[effectIndex];

        GameObject effectPrefab = Resources.Load<GameObject>("BattleVFX/" + effectSettings.effectName);

        GameObject effectGb = Instantiate(effectPrefab, transform);
        effectGb.transform.localEulerAngles = effectSettings.effectRotation;
        effectGb.transform.localPosition = effectSettings.effectPos;

        StartCoroutine(HideObjectCoroutine(effectGb, effectSettings.hideTime));
    }

    private IEnumerator HideObjectCoroutine(GameObject gb, float hideTime)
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
}
