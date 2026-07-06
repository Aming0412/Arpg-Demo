using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class TalentSaveData
{
    public List<string> unlockedNames = new List<string>();
}

/// <summary>
/// 静态存档工具，无需挂载到任何 GameObject
/// </summary>
public static class TalentSaveManager
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "talent_save.json");

    public static void Save(HashSet<TalentNode> unlockedNodes)
    {
        var data = new TalentSaveData();
        foreach (var node in unlockedNodes)
        {
            if (node != null && !node.isBaseTalent && !string.IsNullOrEmpty(node.talentName))
                data.unlockedNames.Add(node.talentName);
        }

        string json = JsonUtility.ToJson(data, prettyPrint: true);
        File.WriteAllText(SavePath, json);
    }

    public static HashSet<string> Load()
    {
        if (!File.Exists(SavePath))
            return new HashSet<string>();

        try
        {
            string json = File.ReadAllText(SavePath);
            var data = JsonUtility.FromJson<TalentSaveData>(json);
            return new HashSet<string>(data?.unlockedNames ?? new List<string>());
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"读取天赋存档失败，使用空存档: {e.Message}");
            return new HashSet<string>();
        }
    }

    public static void Clear()
    {
        if (File.Exists(SavePath))
            File.Delete(SavePath);
    }

    public static string GetSavePath() => SavePath;
}






/// <summary>
/// 负责解锁多个天赋树，并把对应动作注册到 MotionManager
/// </summary>
public class TalentController : MonoBehaviour
{
    public List<TalentTree> talentTrees;
    private HashSet<TalentNode> unlockedNodes = new HashSet<TalentNode>();

    private void Awake()
    {
        LoadProgress();
    }

    private void Start()
    {
        ApplyLoadedTalents();
    }

    private void LoadProgress()
    {
        var savedNames = TalentSaveManager.Load();

        if (talentTrees == null) return;

        foreach (var tree in talentTrees)
        {
            if (tree == null || tree.allNodes == null) continue;
            foreach (var node in tree.allNodes)
            {
                if (node == null) continue;
                node.unlocked = node.isBaseTalent || savedNames.Contains(node.talentName);
            }
        }
    }

    private void ApplyLoadedTalents()
    {
        if (talentTrees == null || talentTrees.Count == 0) return;

        if (MotionManager.Instance == null)
        {
            Debug.LogWarning("⚠️ MotionManager 尚未初始化，跳过天赋动作注册");
            return;
        }

        foreach (var tree in talentTrees)
        {
            if (tree == null || tree.allNodes == null) continue;
            foreach (var node in tree.allNodes)
            {
                if (node == null || !node.unlocked || unlockedNodes.Contains(node)) continue;

                RegisterMotions(node);
                unlockedNodes.Add(node);
            }
        }
    }

    /// <summary>
    /// 解锁天赋并注册动作
    /// </summary>
    public bool UnlockTalent(TalentNode node)
    {
        if (node == null) return false;
        if (unlockedNodes.Contains(node)) return true;

        if (node.requiredNodes != null && node.requiredNodes.Count > 0)
        {
            foreach (var pre in node.requiredNodes)
            {
                if (!unlockedNodes.Contains(pre))
                {
                    Debug.Log($"❌ 无法解锁 {node.talentName}，前置 {pre.talentName} 未解锁");
                    return false;
                }
            }
        }

        if (MotionManager.Instance == null)
        {
            Debug.LogWarning("⚠️ MotionManager 尚未初始化，跳过动作注册");
            return false;
        }

        RegisterMotions(node);
        unlockedNodes.Add(node);
        node.unlocked = true;
        TalentSaveManager.Save(unlockedNodes);

        Debug.Log($"✅ 解锁天赋: {node.talentName}");
        return true;
    }

    /// <summary>
    /// 移除天赋并取消注册动作
    /// </summary>
    public void RemoveTalent(TalentNode node)
    {
        if (node == null || !unlockedNodes.Contains(node)) return;

        UnregisterMotions(node);
        unlockedNodes.Remove(node);
        node.unlocked = false;
        TalentSaveManager.Save(unlockedNodes);

        Debug.Log($"❎ 移除天赋: {node.talentName}");
    }

    public bool HasTalent(string talentName)
    {
        foreach (var node in unlockedNodes)
        {
            if (node != null && node.talentName == talentName)
                return true;
        }
        return false;
    }

    private void RegisterMotions(TalentNode node)
    {
        if (node.motionsToUnlock == null) return;

        foreach (var motion in node.motionsToUnlock)
        {
            if (motion != null)
                MotionManager.Instance.RegisterMotion(motion);
        }
    }

    private void UnregisterMotions(TalentNode node)
    {
        if (MotionManager.Instance == null || node.motionsToUnlock == null) return;

        foreach (var motion in node.motionsToUnlock)
        {
            if (motion != null)
                MotionManager.Instance.UnregisterMotion(motion);
        }
    }
}
