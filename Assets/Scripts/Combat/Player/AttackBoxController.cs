using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;



public class AttackBoxController : MonoBehaviour
{
    private EnemyHealth EH;
    private PlayerController PlayerCon;
    private EnemyController EnemyCon;
    private AttackBoxSettings m_setting;

    [Tooltip("移动攻击盒设置")]
    private Vector3 moveDirection;
    private float moveSpeed;
    private bool isMoving;

    [Tooltip("跟随攻击盒设置")]
    private Transform followParent;

    public void InitialAttackBox(AttackBoxSettings setting, bool moving = false, Vector3 direction = default, float speed = 0f)
    {
        m_setting = setting;
        // 设置位置和缩放
        transform.localScale = m_setting.atkBoxScale;
        transform.position = transform.position + transform.forward *
                            m_setting.atkBoxPos.z + transform.up *
                            m_setting.atkBoxPos.y + transform.right *
                            m_setting.atkBoxPos.x;


        isMoving = moving;
        moveDirection = direction.normalized;
        moveSpeed = speed;

    }



    public void InitialFollowAttackBox(AttackBoxSettings setting, Transform parent)
    {
        m_setting = setting;
        followParent = parent;
        transform.SetParent(parent, false);
        transform.localPosition = setting.atkBoxPos;      // 相对玩家的偏移
        transform.localRotation = Quaternion.identity; // 跟玩家朝向一致
        transform.localScale = setting.atkBoxScale;
        isMoving = false;
        moveDirection = Vector3.zero;
        moveSpeed = 0f;
    }

    void Start()
    {
        PlayerCon = Manager.Instance.GetPlayer();
        EnemyCon = Manager.Instance.GetEnemy();
    }



    void Update()
    {
        if (isMoving)
        {
            transform.position += moveDirection * moveSpeed * Time.deltaTime;
        }
    }



    public AttackBoxSettings GetAttackBoxSettings()
    {
        return m_setting;
    }



    /// <summary>
    /// 归还对象池前重置状态。
    /// </summary>

    public void OnReleaseToPool()
    {
        isMoving = false;
        moveSpeed = 0f;
        moveDirection = Vector3.zero;
        m_setting = null;
        followParent = null;

        transform.SetParent(null);//归还池前重置
        transform.localScale = Vector3.one;
    }



    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth target = other.GetComponent<EnemyHealth>();
            if (target != null && m_setting != null)
            {
                float damage = m_setting.damage;

                DamageData data = new DamageData
                {
                    baseDamage = damage,
                    atkBoxCon = this,
                    hitPoint = other.ClosestPoint(transform.position)
                };

                print("Hit : " + other.gameObject.name + "Damage: " + data.baseDamage);

                // if (target.IsWeak())
                // {
                //     EnemyController targetEnemy = other.GetComponent<EnemyController>();

                //     if (PlayerCon != null)
                //     {
                //         if (targetEnemy != null)
                //         {
                //             targetEnemy.AlignPlayerForExecution(PlayerCon);
                //         }

                //         PlayerCon.ExecuteEnemy();
                //     }

                //     target.Execute();
                //     return;

                // }

                target.TakeDamage(data);

                if (m_setting.hitStopDuration > 0f)
                {
                    Manager.Instance.HitStop(m_setting.hitStopDuration, m_setting.hitStopTimeScale);
                }


                if (PlayerCon != null && PlayerCon.GetCurMotion().animBool == "Claw_ChargeFullAttack")
                {
                    PlayerCon.OnChargeFullAttackHit();
                }

                // if (EnemyCon.IsBreakable())
                // {
                //     AttackBoxSettings atkBox = GetAttackBoxSettings();
                //     EnemyCon.GetHit(atkBox);
                // }

            }
        }
    }
}


