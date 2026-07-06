using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class MaterialSlotSwitcher : MonoBehaviour
{
    [Header("角色渲染器 (SkinnedMeshRenderer)")]
    public SkinnedMeshRenderer targetRenderer;

    [Header("透明材质 (隐藏用)")]
    public Material transparentMaterial;

    [Header("要控制的材质Slot索引 (0开始计数)")]
    public int[] materialIndexes;

    private Material[] originalMats; // 缓存初始材质数组
    private bool isTransparent = false;

    void Awake()
    {
        if (targetRenderer != null)
        {
            // 拷贝一份原始材质数组（不会再变）
            originalMats = targetRenderer.materials.Clone() as Material[];
        }
    }

    // 强制隐藏（替换成透明材质）
    public void Hide()
    {
        if (targetRenderer == null || transparentMaterial == null) return;

        Material[] mats = targetRenderer.materials; // 当前材质数组副本

        foreach (int index in materialIndexes)
        {
            if (index >= 0 && index < mats.Length)
            {
                mats[index] = transparentMaterial;
            }
        }

        targetRenderer.materials = mats;
        isTransparent = true;
    }

    // 强制显示（恢复原始材质）
    public void Show()
    {
        if (targetRenderer == null || originalMats == null) return;

        Material[] mats = targetRenderer.materials;

        foreach (int index in materialIndexes)
        {
            if (index >= 0 && index < mats.Length && index < originalMats.Length)
            {
                mats[index] = originalMats[index];
            }
        }

        targetRenderer.materials = mats;
        isTransparent = false;
    }

    private void HideByIndexes(int[] indexes)
    {
        if (targetRenderer == null || transparentMaterial == null) return;

        Material[] mats = targetRenderer.materials;
        foreach (int i in indexes)
        {
            if (i >= 0 && i < mats.Length)
                mats[i] = transparentMaterial;
        }
        targetRenderer.materials = mats;
    }

    public void HideClaws()
    {
        HideByIndexes(new int[] {  });
    }
}
