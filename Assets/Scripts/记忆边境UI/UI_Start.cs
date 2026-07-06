using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Start : MonoBehaviour
{
   public void OnStartButtonClick()
   {
    SceneManager.LoadScene("Game", LoadSceneMode.Single);
   }

   public void OnQuitButtonClick()
   {
    Debug.Log("退出游戏");
    Application.Quit();
   }

}
