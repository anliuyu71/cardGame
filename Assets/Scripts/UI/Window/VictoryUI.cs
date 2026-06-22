using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VictoryUI : UIBase
{
    public void OnBackToMainMenuClick()
    {
        //返回主界面
        UIManager.Instance.ShowUI<LoginUI>("LoginUI");
        this.Close();
    }
    public void OnQuitGameClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
