using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{
    private static Manager instance;
    public static Manager Instance
    {
        get
        {
            if (instance == null)
                instance = GameObject.FindObjectOfType(typeof(Manager)) as Manager;
                return instance;
        }
    }

    private PlayerController PlayerCon;
    private EnemyController EnemyCon;


    void Awake()
    {
        GameObject playerGb = GameObject.FindWithTag("Player");
        GameObject enemyGb = GameObject.FindWithTag("Enemy");

        PlayerCon = playerGb.GetComponent<PlayerController>();
        EnemyCon = enemyGb.GetComponent<EnemyController>();

    }

    public PlayerController GetPlayer()
    {
        return PlayerCon;
    }

    public EnemyController GetEnemy()
    {
        return EnemyCon;
    }
    public void HitStop(float duration, float slowScale)
    {
        StopAllCoroutines();
        StartCoroutine(FreezeTime(duration, slowScale));
    }

    public void StartFreezeTime(float duration, float slowScale)
    {
        Debug.Log("Freeze Start, scale=" + slowScale);
        StopAllCoroutines();
        StartCoroutine(FreezeTime(duration, slowScale));
    }

    public IEnumerator FreezeTime(float duration, float slowScale)
    {
        Time.timeScale = slowScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }


    /// <summary>
    /// 实现了一个通用的泛型方法 GetFromListRandom<T>，
    /// 它用于从一个传入的任意类型的列表中随机获取一个元素。并且使用了一个更加安全的随机种子生成方式
    /// </summary>
    public T GetFromListRandom<T>(List<T> name)//泛型方法，可处理任意类型的列表，name为传入的列表
    {
        if (name == null)
        {
            return default(T);//返回默认值
        }

        if (name.Count <= 1)
        {
            return name[0];//如果列表中只有 1 个或 0 个元素，直接返回第一个元素
        }

        System.Random ran = new System.Random(GetRandomSeed());//创建 Random 对象，使用安全生成的随机种子（通过 GetRandomSeed()）进行初始化，以提升随机性，避免伪随机规律。

        int index = ran.Next(0, name.Count);//生成一个 [0, name.Count) 范围内的随机整数，表示索引。
        if (name.Count <= index)//安全性检查与返回
        {
            Debug.LogWarning("Index " + index + " null here!");
            return default(T);//如果出现非法索引则返回默认值
        }
        else
        {
            return name[index];//没有则返回该索引
        }
    }

    public int GetRandomSeed()
    {
        byte[] bytes = new byte[4];
        System.Security.Cryptography.RNGCryptoServiceProvider rng = new System.Security.Cryptography.RNGCryptoServiceProvider();
        rng.GetBytes(bytes);
        return System.BitConverter.ToInt32(bytes, 0);
    }



}
