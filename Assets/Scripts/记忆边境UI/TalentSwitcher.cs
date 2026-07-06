using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TalentSwitcher : MonoBehaviour
{
    public List<Button> tabButtons;
    public List<GameObject> treePanels;

    void Start()
    {
        for (int i = 0; i < tabButtons.Count; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => ShowTree(index));
        }
        ShowTree(0);
    }

    void ShowTree(int index)
    {
        for (int i = 0; i < treePanels.Count; i++)
            treePanels[i].SetActive(i == index);
    }
}
