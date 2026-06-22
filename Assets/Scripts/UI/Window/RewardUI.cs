using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 战斗奖励卡牌选择UI
/// </summary>
public class RewardUI : UIBase
{
    private Transform container;
    private Text titleTxt;
    private Transform cardRoot;
    private Button skipButton;

    private List<CardItem> rewardCardItems = new List<CardItem>();

    private void Awake()
    {
        //找到Container
        container = transform.Find("Container");

        // 从Container中找子物体
        titleTxt = container.Find("Title").GetComponent<Text>();
        cardRoot = container.Find("CardRoot");
        skipButton = container.Find("SkipButton").GetComponent<Button>();

        skipButton.onClick.AddListener(OnSkipButtonClick);
    }
    public override void Show()
    {
        base.Show();
        InitRewardCards();
    }
    /// <summary>
    /// 初始化奖励卡牌
    /// </summary>
    private void InitRewardCards()
    {
        if (titleTxt != null)
        {
            titleTxt.text = "选择一张卡牌作为奖励";
        }
        // 清除之前的卡牌
        ClearRewardCards();
        // 从卡牌库随机获取3张卡牌
        List<string> randomCardIds = CardLibraryManager.Instance.GetRandomCards(3);
        // 为每张卡牌创建UI
        for (int i = 0; i < randomCardIds.Count; i++)
        {
            CreateRewardCardItem(randomCardIds[i]);
        }
    }
    /// <summary>
    /// 创建奖励卡牌项
    /// </summary>
    private void CreateRewardCardItem(string cardId)
    {
        // 加载CardItem Prefab
        GameObject obj = Instantiate(Resources.Load("UI/CardItem"), cardRoot) as GameObject;
        obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1000, -700);

        // 获取卡牌数据
        Dictionary<string, string> data = GameConfigManager.Instance.GetCardById(cardId);

        // 使用反射加载脚本 - 同FightUI逻辑
        CardItem item = obj.AddComponent(System.Type.GetType(data["Script"])) as CardItem;
        item.Init(data);

        //设置为不可交互（禁止缩放、移动等动画）
        item.isInteractable = false;

        // 添加点击事件回调 - 选中卡牌
        AddCardSelectListener(item, cardId);
        rewardCardItems.Add(item);
    }

    /// <summary>
    /// 为卡牌添加选中事件
    /// </summary>
    private void AddCardSelectListener(CardItem item, string cardId)
    {
        // 获取卡牌上的Button组件（如果有的话）
        Button cardButton = item.GetComponent<Button>();
        if (cardButton != null)
        {
            cardButton.onClick.AddListener(() => OnCardSelected(cardId, item));
        }
        else
        {
            // 如果没有Button，添加一个
            cardButton = item.gameObject.AddComponent<Button>();
            cardButton.onClick.AddListener(() => OnCardSelected(cardId, item));
        }
    }

   


    //卡牌被选中
    private void OnCardSelected(string cardId, CardItem selectedCard)
    {
        // 添加卡牌到玩家牌库
        RoleManager.Instance.cardList.Add(cardId);

        Debug.Log($"玩家选择了卡牌: {cardId}");

        // 使用UIManager隐藏UI
        UIManager.Instance.HideUI("RewardUI");
    }

    //跳过奖励
    private void OnSkipButtonClick()
    {
        Debug.Log("玩家跳过了奖励");
        Hide();
    }
    public override void Hide()
    {
        base.Hide();
        ClearRewardCards();
    }
    public override void Close()
    {
        ClearRewardCards();
        base.Close();
    }
    // 清除所有奖励卡牌
    private void ClearRewardCards()
    {
        foreach (var card in rewardCardItems)
        {
            Destroy(card.gameObject);
        }
        rewardCardItems.Clear();
    }
}
