using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    private Transform AttackBox;
    public Transform PlayerTransform;
    public float DetectionRange;
    public float AttackRange;
    private EnemyController EC;
    private PlayerController PC;
    public GameObject swordWavePrefab;
    void Start()
    {
        EC = GetComponent<EnemyController>();
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        if (Player != null)
        {
            PlayerTransform = Player.transform;
            PC = Player.GetComponent<PlayerController>();
        }
    }


    void Update()
    {

    }

    /// <summary>
    /// 敌人固定攻击盒
    /// </summary>
    public void CreateEneAtkBox(int EneAtkBoxIndex)
    {
        if (PlayerTransform == null)
        {
            Debug.LogWarning("没有找到玩家！");
            return;
        }

        if (EC == null ||
            EC.GetCurMotion() == null ||
            EneAtkBoxIndex < 0 ||
            EneAtkBoxIndex >= EC.GetCurMotion().atkBoxSettings.Length) return;

        if (PC != null)
        {
            //获取攻击盒配置
            AttackBoxSettings attackBoxSettings = EC.GetCurMotion().atkBoxSettings[EneAtkBoxIndex];
            //加载攻击盒
            GameObject EnemyatkBoxPrefab = Resources.Load<GameObject>("EnemyAttackBox");
            //实例化攻击盒
            GameObject EnemyatkBoxGb = Instantiate(EnemyatkBoxPrefab, transform.position, transform.rotation);
            //初始化攻击盒
            EnemyatkBoxGb.GetComponent<EnemyAttackBoxControl>().InitialEnemyAttackBox(attackBoxSettings, transform);
            //攻击盒销毁携程
            StartCoroutine(HideObjectCoroutine(EnemyatkBoxGb, attackBoxSettings.hideTime));
        }
    }


    /// <summary>
    /// 敌人移动攻击盒
    /// </summary>
    public void CreateEneMovinAtkBox(int EneAtkBoxIndex)
    {
        if (PlayerTransform == null)
        {
            Debug.LogWarning("没有找到玩家！");
            return;
        }

        // 判空和索引检查
        if (EC == null ||
            EC.GetCurMotion() == null ||
            EneAtkBoxIndex < 0 ||
            EneAtkBoxIndex >= EC.GetCurMotion().atkBoxSettings.Length) return;

        if (PC != null)
        {
            //获取攻击盒配置
            AttackBoxSettings attackBoxSettings = EC.GetCurMotion().atkBoxSettings[EneAtkBoxIndex];

            //生成攻击盒预制体
            GameObject EnemyatkBoxPrefab = Resources.Load<GameObject>("EnemyAttackBox");
            GameObject EnemyatkBoxGb = Instantiate(EnemyatkBoxPrefab, transform.position, transform.rotation);

            Vector3 direction = transform.forward;
            float moveSpeed = 40f;
            //初始化攻击盒
            EnemyatkBoxGb.GetComponent<EnemyAttackBoxControl>().InitialEnemyAttackBox(attackBoxSettings, transform, true, direction, moveSpeed);

            if (swordWavePrefab != null)
            {
                GameObject swordWave = Instantiate(swordWavePrefab);
                swordWave.transform.SetParent(EnemyatkBoxGb.transform);
                swordWave.transform.localPosition = Vector3.zero;
                swordWave.transform.localRotation = Quaternion.Euler(180f, 0f, 0f);
            }

            //攻击盒销毁携程
            StartCoroutine(HideObjectCoroutine(EnemyatkBoxGb, attackBoxSettings.hideTime));
        }
    }

    IEnumerator HideObjectCoroutine(GameObject gb, float hideTime)
    {
        yield return new WaitForSeconds(hideTime);
        Destroy(gb);
    }
}

