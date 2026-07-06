using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct DamageData
{
    public float baseDamage;
    public float criticalMultiplier;
    public bool isCritical;
    public Vector3 hitPoint;
    public Transform attacker;
    public AttackBoxController atkBoxCon;
    public EnemyAttackBoxControl EneAtkBoxCon;
}
