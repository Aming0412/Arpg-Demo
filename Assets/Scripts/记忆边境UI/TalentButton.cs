using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TalentButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI元素")]
    public Button button;
    public Image frame;
    public Color unlockedColor = Color.gray;
    public Color lockedColor = Color.white;

    [Header("逻辑绑定")]
    public TalentNode linkedNode;  // 在 Inspector 里手动指定
    private TalentController controller;

    // [Header("天赋描述")]
    // public string talentName;
    // [TextArea]
    // public string description; // 在 Inspector 里填写天赋描述文本

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();
    }

    void Start()
    {
        controller = FindObjectOfType<TalentController>();
        UpdateVisual();
    }

    void OnEnable()
    {
        UpdateVisual();
    }

    /// <summary>
    /// 鼠标点击（左键解锁，右键取消）
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (linkedNode == null || controller == null)
            return;

        // 左键 → 解锁天赋
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            controller.UnlockTalent(linkedNode);
            UpdateVisual();
        }
        // 右键 → 取消解锁
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            controller.RemoveTalent(linkedNode);
            UpdateVisual();
        }
    }

    /// <summary>
    /// 鼠标移入显示描述
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        // if (!string.IsNullOrEmpty(description))
        // {
        //     string text = $"<b>{talentName}</b>\n{description}";
        //     TalentDescriptionPanel.Instance.ShowDescription(text);
        // }
        if (linkedNode != null)
        {
            string talentName = linkedNode.talentName;
            string description = linkedNode.description;
            string text = $"<b>{talentName}</b>\n{description}";
            TalentDescriptionPanel.Instance.ShowDescription(text);
        }


    }

    /// <summary>
    /// 鼠标移出隐藏描述
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        TalentDescriptionPanel.Instance.HideDescription();
    }

    private void UpdateVisual()
    {
        if (linkedNode == null) return;

        if (frame != null)
            frame.color = linkedNode.unlocked ? unlockedColor : lockedColor;

        if (button != null)
            button.interactable = true; // 保持可点击（右键需要）
    }
}
