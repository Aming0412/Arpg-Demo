using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 收集所有节点，方便 Inspector 管理
/// </summary>
[CreateAssetMenu(menuName =("Talent/TalentTree"))]
public class TalentTree : ScriptableObject
{
    public List<TalentNode> allNodes;
}
