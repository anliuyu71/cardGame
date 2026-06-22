using UnityEngine;

public class EscSettingController : MonoBehaviour
{
    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (UIManager.Instance == null)
            return;

        if (UIManager.Instance.Find("LoginUI") != null)
            return;

        UIBase settingUI = UIManager.Instance.Find("SettingUI");

        if (settingUI != null)
            settingUI.Close();
        else
            UIManager.Instance.ShowUI<SettingUI>("SettingUI");
    }
}
