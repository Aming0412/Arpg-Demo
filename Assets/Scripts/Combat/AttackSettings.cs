using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class AttackSettings : ScriptableObject
{   
    public string attackName;
    public float damage;
    public Vector3 hitBoxPos;
    public Vector3 hitBoxSca;
    public float hideTime;
}
