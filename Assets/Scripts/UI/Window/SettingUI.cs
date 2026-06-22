using UnityEngine;
using UnityEngine.EventSystems;

public class SettingUI : UIBase
{
    private void Awake()
    {
        Register("bg/saveQuitBtn").onClick = OnSaveQuitClick;
        Register("bg/closeBtn").onClick = OnCloseClick;
    }

    private void OnSaveQuitClick(GameObject obj, PointerEventData pData)
    {
        SaveLoadManager.SaveGame();

        if (FightManager.Instance != null)
            FightManager.Instance.fightUnit = null;

        UIManager.Instance.CloseAllUI();
        UIManager.Instance.ShowUI<LoginUI>("LoginUI");
    }

    private void OnCloseClick(GameObject obj, PointerEventData pData)
    {
        Close();
    }
}
