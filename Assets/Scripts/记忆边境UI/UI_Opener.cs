using UnityEngine;
using UnityEngine.EventSystems;

public class UIOpener : MonoBehaviour
{
    [Header("天赋树主面板")]
    public GameObject talentPanel;  // 指向你的 TalentPanel 对象

    private bool isOpen = false;

    void Update()
    {
        // 按下 O 键开关天赋树
        if (Input.GetKeyDown(KeyCode.O))
        {
            ToggleTalentUI();
        }
    }

    public void ToggleTalentUI()
    {
        isOpen = !isOpen;
        talentPanel.SetActive(isOpen);

        if (isOpen)
        {
            // 暂停游戏
            Time.timeScale = 0f;

            // 显示鼠标光标
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            // 选中第一个 UI 元素（可选，防止UI操作失效）
            EventSystem.current.SetSelectedGameObject(null);
        }
        else
        {
            // 恢复游戏
            Time.timeScale = 1f;
            // 隐藏鼠标光标
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
