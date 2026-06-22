using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RestPopupUI : UIBase
{
    [SerializeField]private Image popupImage;

    public override void Show()
    {
        base.Show();

        if (popupImage == null)
        {
            // 找到名称为PopupImage的子物体，然后获取它的Image组件
            Transform popupImageTransform = transform.Find("PopupImage");
            if (popupImageTransform != null)
            {
                popupImage = popupImageTransform.GetComponent<Image>();
            }
        }
        if (popupImage == null)
        {
            Debug.LogError("找不到PopupImage组件！");
            return;

        }

        // 设置初始透明度为255
        popupImage.color = new Color(popupImage.color.r, popupImage.color.g, popupImage.color.b, 255f);

        // 淡入 -> 停留 -> 淡出动画
        popupImage.DOFade(1f, 0.5f)
            .OnComplete(() =>
            {
                popupImage.DOFade(0f, 0.5f).SetDelay(1f)
                    .OnComplete(() =>
                    {
                        this.Hide();
                        UIManager.Instance.CloseUI("RestChoiceUI");
                        UIManager.Instance.ShowUI<MapUI>("MapUI");
                    });
            });
    }
}
