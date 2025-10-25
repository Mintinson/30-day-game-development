using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_MainMenu : MonoBehaviour
{
    public void OnStartButtonPressed()
    {
        GameManager.instance.ContinuePlay();
    }

    public void OnQuitButtonPressed()
    {
        // 退出游戏
        Application.Quit();
    }
}
