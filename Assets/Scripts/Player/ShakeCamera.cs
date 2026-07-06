using UnityEngine;
using Cinemachine;

public class CameraShakeCinemachine : MonoBehaviour
{
    public static CameraShakeCinemachine Instance;

    private CinemachineVirtualCamera virtualCamera;
    private CinemachineBasicMultiChannelPerlin perlin;
    private float shakeTimer;
    private float shakeDuration;
    private float startingIntensity;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        virtualCamera = GetComponent<CinemachineVirtualCamera>();
        if (virtualCamera != null)
            perlin = virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }

    void Update()
    {
        if (perlin == null) return;

        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;

            float normalizedTime = 1f - (shakeTimer / shakeDuration);
            // 可在这里让强度随时间衰减
            perlin.m_AmplitudeGain = Mathf.Lerp(startingIntensity, 0f, normalizedTime);

            if (shakeTimer <= 0f)
                perlin.m_AmplitudeGain = 0f;
        }
    }

    /// <summary>
    /// 震动虚拟相机
    /// </summary>
    /// <param name="intensity">震动强度（通常 0.5 ~ 2）</param>
    /// <param name="duration">持续时间</param>
    public void Shake(float intensity, float duration)
    {
        if (perlin == null)
        {
            Debug.LogWarning("未找到 CinemachineBasicMultiChannelPerlin 组件，请在 VirtualCamera 上添加 Noise 扩展。");
            return;
        }

        startingIntensity = intensity;
        perlin.m_AmplitudeGain = intensity;
        shakeDuration = duration;
        shakeTimer = duration;
    }
}
