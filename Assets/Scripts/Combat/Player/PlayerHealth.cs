using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float maxHP = 100f;
    public float currentHP;
    private bool isDead = false;
    public Image HPBar;
    private float lerpSpeed = 3;
    private PlayerController PC;
    public Transform lastAttacker;
    public GameObject hitEffectPrefab;

    void Start()
    {
        currentHP = maxHP;
        PC = GetComponent<PlayerController>();
    }

    void Update()
    {
        BarFill();
    }

    public void TakeDamage(DamageData data)
    {
        if (PC.IsInvincible2() || PC.IsInvincible() || PC.IsInvincible3()) return;

        if (data.attacker != null)
            lastAttacker = data.attacker;

        PC.GetHit(data.EneAtkBoxCon.GetAttackBoxSettings());

        float finalDamage = data.baseDamage;
        currentHP -= finalDamage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, data.hitPoint, Quaternion.identity);
            effect.transform.SetParent(transform);
            Destroy(effect, 0.5f); // 自动销毁
        }

        CheckDeath();

        print("Player Get Hurt: " + data.baseDamage);
    }

    private void BarFill()
    {
        if (HPBar != null)
        {
            float target = currentHP / maxHP;
            HPBar.fillAmount = Mathf.Lerp(HPBar.fillAmount, target, lerpSpeed * Time.deltaTime);
        }
    }

    private void CheckDeath()
    {
        if (currentHP <= 0 && !isDead)
        {
            isDead = true;
            PC.Death();
        }
    }

    public bool IsDead() => isDead;
}

