using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardLibraryManager
{

    /// <summary>
    /// 卡牌库管理器 - 存储所有可用的卡牌
    /// </summary>
    public static CardLibraryManager Instance = new CardLibraryManager();

    // 存储所有卡牌ID的列表
    private List<string> allCardList = new List<string>();

    /// <summary>
    /// 初始化卡牌库 - 从配置文件加载所有卡牌
    /// </summary>
    public void Init()
    {
        allCardList.Clear();

        // 获取所有卡牌配置
        List<Dictionary<string, string>> cardLines = GameConfigManager.Instance.GetCardLines();

        foreach (var cardData in cardLines)
        {
            if (cardData.ContainsKey("Id"))
            {
                allCardList.Add(cardData["Id"]);
            }
        }
    }
    /// <summary>
    /// 获取卡牌库中的所有卡牌ID
    /// </summary>
    public List<string> GetAllCardIds()
    {
        return new List<string>(allCardList);
    }
    /// <summary>
    /// 随机获取N张不重复的卡牌ID
    /// </summary>
    public List<string> GetRandomCards(int count)
    {
        List<string> randomCards = new List<string>();
        List<string> tempList = new List<string>(allCardList);
        // 确保count不超过总卡牌数
        count = Mathf.Min(count, tempList.Count);
        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(0, tempList.Count);
            randomCards.Add(tempList[randomIndex]);
            tempList.RemoveAt(randomIndex);
        }
        return randomCards;
    }
}

