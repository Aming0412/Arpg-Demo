using UnityEngine;
using UnityEngine.UI;

public class TalentDescriptionPanel : MonoBehaviour
{
    public static TalentDescriptionPanel Instance;
    public Text talentInfo; 

    void Awake()
    {
        Instance = this;
        HideDescription();
    }

    public void ShowDescription(string Tinfo)
    {
        talentInfo.text = Tinfo;
        gameObject.SetActive(true);
    }

    public void HideDescription()
    {
        talentInfo.text = "";
        gameObject.SetActive(false);
    }
}
