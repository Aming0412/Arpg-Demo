using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeathUI : MonoBehaviour
{
    public GameObject DeathPanel;

    public void ShowDeathPanel()
    {
        StartCoroutine(ShowDeathUI());
    }

    public IEnumerator ShowDeathUI()
    {
        yield return new WaitForSeconds(2f);
        DeathPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
    }

    public void QuitGame()
    {
        SceneManager.LoadScene("StartScene", LoadSceneMode.Single);
    }
}
