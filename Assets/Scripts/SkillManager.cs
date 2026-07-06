using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public SkillSlot[] skillSlots = new SkillSlot[0]; // 技能槽
    public MotionState[] allMotions; // 所有可用技能

    //装备技能到槽位
    public void AssignSkillSlot(int slotIndex, MotionState motion)
    {
        if (slotIndex < 0 || slotIndex >= skillSlots.Length) return;
        skillSlots[slotIndex].SkillMotion = motion;

    }

    [System.Serializable]
    public class Skill
    {
        public string skillName; // 动画名
        public GameObject effectPrefab; // 特效
    }

    // 技能槽
    [System.Serializable]
    public class SkillSlot
    {
        public MotionState SkillMotion; // 当前槽位绑定的技能
    }
}
