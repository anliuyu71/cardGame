using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


//战斗卡牌管理器
public class FightCardManager : MonoBehaviour
{
    public static FightCardManager Instance = new FightCardManager();

    public List<string> cardList; //卡堆集合
    public List<string> usedCardList;//弃牌堆集合

    //初始化
    public void Init()
    {
        cardList = new List<string>();
        usedCardList = new List<string>();

        //定义临时集合
        List<string> tempList = new List<string>();
        //将玩家的卡牌存入临时集合
        tempList.AddRange(RoleManager.Instance.cardList);

        //随机抽取卡牌放入卡堆
        while (tempList.Count>0)
        {
            //随机下标
            int tempIndex = Random.Range(0, tempList.Count);

            //添加到卡堆
            cardList.Add(tempList[tempIndex]);

            //删除临时集合中的卡牌
            tempList.RemoveAt(tempIndex);
        }
        Debug.Log(cardList.Count);
    }

    //是否有卡
    public bool HasCard()
    {
        return cardList.Count > 0;
    }
    //抽卡
    public string DrawCard()
    {
        string id = cardList[cardList.Count - 1];

        cardList.RemoveAt(cardList.Count - 1);

        return id;
    }

}
