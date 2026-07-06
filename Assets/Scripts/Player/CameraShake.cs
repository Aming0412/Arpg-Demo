using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    private Vector3 originalPosition; // 记录原始位置
    private Coroutine shakeCoroutine; // 保存协程，方便停止

    void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// 触发相机震屏
    /// </summary>
    /// <param name="intensity">震动强度（推荐 0.1 ~ 1）</param>
    /// <param name="duration">震动持续时间（秒）</param>

    public void Shake(float intensity, float duration)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originalPosition; // 恢复原位置
        }

        shakeCoroutine = StartCoroutine(DoShake(intensity, duration));
    }

    /// <summary>
    /// 震屏协程
    /// </summary>
    private IEnumerator DoShake(float intensity, float duration)
    {
        originalPosition = transform.localPosition;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float shakeAmount = intensity * (1 - elapsedTime / duration); // 逐渐减少震动

            // 计算随机震动偏移
            float offsetX = (Random.value * 2 - 1) * shakeAmount;
            float offsetY = (Random.value * 2 - 1) * shakeAmount;
            float offsetZ = (Random.value * 2 - 1) * shakeAmount; // Z轴震动减少，避免画面扭曲

            transform.localPosition = originalPosition + new Vector3(offsetX, offsetY, 0f);
            yield return null;
        }
        transform.localPosition = originalPosition; // 震动结束，恢复原位置
    }
}
