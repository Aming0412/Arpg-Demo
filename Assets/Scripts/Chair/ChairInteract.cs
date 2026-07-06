using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChairInteract : MonoBehaviour
{
    public Transform sitPoint; // 坐下点
    private bool isOccupied = false;

    private void OnDrawGizmos()
    {
        if (sitPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 3f);
        }
    }

    public bool CanSit() => !isOccupied;

    public void SetOccupied(bool value)
    {
        isOccupied = value;
    }
}
