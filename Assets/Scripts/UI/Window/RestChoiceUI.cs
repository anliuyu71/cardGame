using UnityEngine;
using UnityEngine.UI;

public class RestChoiceUI : UIBase
{
    /// <summary>
    /// 选择休息：增加5点生命上限,回复所有生命
    /// </summary>
    public void OnRestButtonClicked()
    {
        RoleManager.Instance.IncreaseMaxHp(5);
        RoleManager.Instance.RestoreMaxHp();
        // 关闭当前UI
        this.Hide();
        // 打开休息弹窗提示UI
        UIManager.Instance.ShowUI<RestPopupUI>("RestPopupUI");
    }

    /// <summary>
    /// 选择选卡：打开奖励UI
    /// </summary>
    public void OnChooseCardButtonClicked()
    {
        // 打开RewardUI
        UIManager.Instance.ShowUI<RewardUI>("RewardUI");

        // 关闭当前UI
        this.Hide();
        UIManager.Instance.ShowUI<MapUI>("MapUI");
    }
}
