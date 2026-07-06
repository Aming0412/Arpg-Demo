using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

public class EnemyAttackBoxControl : MonoBehaviour
{

  // 引用
  private PlayerController PlayerCon;

  //攻击盒参数
  private AttackBoxSettings Ene_Settings;
  private Transform _attacker;

  //移动攻击盒相关
  private Vector3 moveDirection;
  private float moveSpeed;
  private bool isMoving;

  //初始化方法
  public void InitialEnemyAttackBox(AttackBoxSettings setting, Transform attacker, bool moving = false, Vector3 direction = default, float speed = 0f)
  {
    Ene_Settings = setting;
    _attacker = attacker;
    transform.localScale = Ene_Settings.atkBoxScale;
    transform.position = transform.position + transform.forward *
                        Ene_Settings.atkBoxPos.z + transform.up *
                        Ene_Settings.atkBoxPos.y + transform.right *
                        Ene_Settings.atkBoxPos.x;

    isMoving = moving;
    moveDirection = direction.normalized;
    moveSpeed = speed;
  }

  public AttackBoxSettings GetAttackBoxSettings()
  {
    return Ene_Settings;
  }

  void Start()
  {
    PlayerCon = Manager.Instance.GetPlayer();
  }

  void Update()
  {
    if (isMoving)//如果移动攻击盒
    {
      transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
  }

  public void OnTriggerEnter(Collider other)
  {
    if (other.CompareTag("Player"))
    {
      if (PlayerCon == null || _attacker == null) return;

      PlayerHealth target = other.GetComponent<PlayerHealth>();

      if (target != null && Ene_Settings != null && !PlayerCon.IsInvincible() && !PlayerCon.IsInvincible2())
      {
        float damage = Ene_Settings.damage;

        DamageData data = new DamageData
        {
          baseDamage = damage,
          EneAtkBoxCon = this,
          attacker = _attacker,
          hitPoint = other.ClosestPoint(transform.position)
        };

        print("Hit : " + other.gameObject.name);

        // if (PlayerCon.IsInvincible2() || PlayerCon.IsInvincible() || PlayerCon.IsInvincible3())
        // {
          target.TakeDamage(data);
        // }


        //顿帧
        if (Ene_Settings.hitStopDuration > 0f)
        {
          Manager.Instance.HitStop(Ene_Settings.hitStopDuration, Ene_Settings.hitStopTimeScale);
        }
      }

      // ② 玩家当前有动作 && 敌人当前有动作
      if (PlayerCon.GetCurMotion() != null)
      {
        // 完美闪避
        if (PlayerCon.IsInvincible())
        {
          PlayerCon.PerfectDodge();
        }

        //弹反
        if (PlayerCon.IsInvincible2())
        {
          AttackBoxSettings atkBox = GetAttackBoxSettings();
          PlayerCon.ParrySettings(atkBox);
        }
      }
      else
      {
        Debug.LogError("curMotion 为空，无法判断玩家状态！");
      }
    }
  }
}



