using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("HP")]
    public float maxHP;
    public float currentHP;

    [Header("Wound")]
    public float maxWound;
    public float currentWound;

    [Header("Damage Bar")]
    public float maxParryBar;
    public float currentParryBar;

    [Header("Wound Recovery Settings")]
    public float woundRecoveryRate;
    public float woundRecoveryDelay;
    private float lastWoundDamageTime;

    [Header("Bar UI")]
    public Image HPBar;
    public Image woundBar;
    private float lerpSpeed = 3;

    private bool isDead = false;
    private bool isWeak = false;
    private bool isParryFull = false;
    private EnemyController EC;

    public GameObject hitEffectPrefab;

    void Start()
    {
        currentHP = maxHP;
        currentWound = maxWound;
        currentParryBar = maxParryBar;
        EC = GetComponent<EnemyController>();
        FillBar(); // 初始化 UI
    }

    void Update()
    {
        if (IsDead()) return;
        FillBar();
        HandleWoundRecovery();
        HandleParryBarRecovery();
    }

    private void FillBar()
    {
        if (HPBar != null)
        {
            float target = currentHP / maxHP;
            HPBar.fillAmount = Mathf.Lerp(HPBar.fillAmount, target, lerpSpeed * Time.deltaTime);
        }

        if (woundBar != null)
        {
            float target = currentWound / maxWound;
            woundBar.fillAmount = Mathf.Lerp(woundBar.fillAmount, target, lerpSpeed * Time.deltaTime);
        }
    }

    public void TakeDamage(DamageData data)
    {
        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, data.hitPoint, Quaternion.identity);
            effect.transform.SetParent(transform);
            Destroy(effect, 0.5f); // 自动销毁
        }

        float finalDamage = data.baseDamage;

        // 根据攻击类型扣血 or 扣霸体
        if (data.atkBoxCon != null)
        {
            var atkSettings = data.atkBoxCon.GetAttackBoxSettings();
            switch (atkSettings.attackType)
            {
                case AttackType.S:
                    currentWound -= finalDamage;
                    currentWound = Mathf.Clamp(currentWound, 0, maxWound);
                    currentParryBar -= finalDamage;
                    lastWoundDamageTime = Time.time;
                    break;

                case AttackType.M:
                    currentHP -= finalDamage;
                    currentHP = Mathf.Clamp(currentHP, 0, maxHP);
                    currentHP = Mathf.Max(currentHP, currentWound);
                    break;
            }
        }
        EC.GetHit(data.atkBoxCon.GetAttackBoxSettings());
        CheckWeakOrDeath();

    }

    private void CheckWeakOrDeath()
    {
        if (currentHP <= 0 && !isDead && !isWeak)
        {
            isWeak = true;
            EC.Weak();
        }
    }

    private void HandleWoundRecovery()
    {
        // 如果离上次受伤已经超过 delay，开始恢复
        if (Time.time - lastWoundDamageTime >= woundRecoveryDelay && currentWound < maxWound)
        {
            currentWound += woundRecoveryRate * Time.deltaTime;
            currentWound = Mathf.Clamp(currentWound, 0, maxWound);

            // 保证 HP ≥ Wound
            if (currentHP < currentWound)
                currentHP = currentWound;
        }
    }

    private void HandleParryBarRecovery()
    {
        if (currentParryBar <= 0)
        {
            isParryFull = false;
            currentParryBar = maxParryBar;
        }
    }

    public bool IsDead() => isDead;
    public bool IsWeak() => isWeak;
}
