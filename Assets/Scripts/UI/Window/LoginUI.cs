using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//开始界面（要继承UIBase）
public class LoginUI : UIBase
{
    
    private void Awake()
    {
        //开始游戏
        Register("bg/startBtn").onClick = onStartGameBtn;
        Register("bg/continueBtn").onClick = onContinueGameBtn;
        Register("bg/quitBtn").onClick = onQuitGameClick;
        Debug.Log("点击开始");

        Button continueBtn = transform.Find("bg/continueBtn").GetComponent<Button>();
        continueBtn.interactable = SaveLoadManager.HasSave();

    }
    private void onStartGameBtn(GameObject obj,PointerEventData pData)
    {
        SaveLoadManager.ClearPendingLoad();
        RoleManager.Instance.Init();

        //关闭login界面
        Close();
        UIManager.Instance.ShowUI<MapUI>("MapUI");
        Debug.Log("打开 MapUI");
        //战斗初始化
        //FightManager.Instance.ChangeType(FightType.Init);
    }
    private void onContinueGameBtn(GameObject obj, PointerEventData pData)
    {
        if (!SaveLoadManager.PrepareLoad())
        {
            Debug.Log("没有可读取的存档");
            return;
        }

        Close();
        UIManager.Instance.ShowUI<MapUI>("MapUI");
    }

    public void onQuitGameClick(GameObject obj, PointerEventData pData)
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
}
