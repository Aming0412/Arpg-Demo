using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 2f;
    public KeyCode interactKey = KeyCode.E;

    private bool isSitting = false;
    private ChairInteract currentChair;
    private Animator animator;
    private CharacterController controller;
    private PlayerController PC;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        PC = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (!isSitting)
        {
            DetectChair();

            if (currentChair != null && Input.GetKeyDown(interactKey))
                SitDown(currentChair);
        }
        else
        {
            // 坐下状态中按E起立
            if (Input.GetKeyDown(interactKey))
                StandUp();
        }
    }

    void DetectChair()
    {
        // 只在非坐下状态下检测
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRange);
        currentChair = null;

        foreach (var hit in hits)
        {
            ChairInteract chair = hit.GetComponent<ChairInteract>();
            if (chair != null && chair.CanSit())
            {
                currentChair = chair;
                break;
            }
        }
    }

    void SitDown(ChairInteract chair)
    {
        Debug.Log("坐下");
        if (chair == null || !chair.CanSit()) return;

        isSitting = true;
        chair.SetOccupied(true);
        currentChair = chair;

        // 对齐位置朝向
        Transform sitPoint = chair.sitPoint;
        transform.position = sitPoint.position;
        transform.rotation = sitPoint.rotation;

        // 禁用控制器
        controller.enabled = false;

        // 播放坐下动画
        PC.ChangeMotion("ArchiveSitStart");
    }

    void StandUp()
    {
        Debug.Log("起立");
        if (!isSitting) return;

        isSitting = false;
        PC.ChangeMotion("ArchiveGetUp");

        StartCoroutine(EnableControlAfterDelay(1.0f));
    }

    IEnumerator EnableControlAfterDelay(float delay)
    {
        Debug.Log("恢复控制 + 椅子释放");
        yield return new WaitForSeconds(delay);

        // 恢复控制器
        controller.enabled = true;

        // 椅子解除占用
        if (currentChair != null)
        {
            currentChair.SetOccupied(false);
            currentChair = null; // ✅ 关键：清空引用
        }
    }
    public bool IsSitting() => isSitting;
}

