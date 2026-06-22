using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;
//战斗界面
public class FightUI : UIBase
{
    private Text cardCountTxt;//卡牌数量
    private Text usedCardCountTxt; //弃牌堆
    private Text powerTxt;//能量值(后续拓展为多个能量类型)

    private Text powerTxt_red;//红色能量值
    private Text powerTxt_bule;//蓝色能量值
    private Text powerTxt_green;//绿色能量值


    private Text hpTxt;//生命值
    private Image hpImg;
    private Text defenseTxt;//防御值
    private List<CardItem> cardItemList;//存储卡牌物体的集合
    private void Awake()
    {
        cardItemList = new List<CardItem>();
        cardCountTxt = transform.Find("hasCard/icon/Text").GetComponent<Text>();//路径是FightUI对应元素的位置
        usedCardCountTxt = transform.Find("noCard/icon/Text").GetComponent<Text>();

        powerTxt = transform.Find("mana/Text").GetComponent<Text>();
        powerTxt_red = transform.Find("redmana/Text").GetComponent<Text>();
        powerTxt_bule = transform.Find("bulemana/Text").GetComponent<Text>();
        powerTxt_green = transform.Find("greenmana/Text").GetComponent<Text>();


        hpTxt = transform.Find("hp/moneyTxt").GetComponent<Text>();
        hpImg = transform.Find("hp/fill").GetComponent<Image>();
        defenseTxt = transform.Find("hp/fangyu/Text").GetComponent<Text>();
        transform.Find("turnBtn").GetComponent<Button>().onClick.AddListener(onChangeTurnBtn);

    }

    //玩家回合结束，切换到敌人回合
    private void onChangeTurnBtn()
    {
        //只有玩家回合才能切换
        if(FightManager.Instance.fightUnit is Fight_PlayerTurn)
        {
            FightManager.Instance.ChangeType(FightType.Enemy);
        }
    }

    private void Start()
    {
        UpdateHp();
        UpdatePower();
        UpdateDefense();
        UpdateCardCount();
        UpdateUsedCardCound();
    }
    //获取当前手牌数量
    public int GetCardCountInHand()
    {
        return cardItemList.Count;
    }

    //更新血量显示
    public void UpdateHp()
    {
        hpTxt.text = FightManager.Instance.CurHp + "/" + FightManager.Instance.MaxHp;
        hpImg.fillAmount = (float)FightManager.Instance.CurHp / FightManager.Instance.MaxHp;

    }
    //更新能量显示，后续有多个能量，我计划在能量显示中分三个，然后设计多个能量的位置，能量多少先用数字显示 
    public void UpdatePower()
    {
        powerTxt.text = FightManager.Instance.CurPowerCount + "/" + FightManager.Instance.MaxPowerCount;
        powerTxt_red.text = FightManager.Instance.CurPowerCount_red + "/" + FightManager.Instance.MaxPowerCount_red;
        powerTxt_bule.text = FightManager.Instance.CurPowerCount_blue + "/" + FightManager.Instance.MaxPowerCount_bule ;
        powerTxt_green.text = FightManager.Instance.CurPowerCount_green + "/" + FightManager.Instance.MaxPowerCount_green;
    }
    //更新防御值显示
    public void UpdateDefense()
    {
        defenseTxt.text = FightManager.Instance.DefenseCount.ToString();
    }
    //更新卡堆数量
    public void UpdateCardCount()
    {
        cardCountTxt.text = FightCardManager.Instance.cardList.Count.ToString();
    }
    //更新弃牌堆数量
    public void UpdateUsedCardCound()
    {
        usedCardCountTxt.text = FightCardManager.Instance.usedCardList.Count.ToString();
    }

    //创建卡牌物体
    public void CreateCardItem(int count)
    {
        for (int i = 0; i < count; i++)
        {
            //每抽一张之前都检查
            if (FightCardManager.Instance.HasCard() == false)
            {
                FightCardManager.Instance.Init();

                //更新弃牌堆数量
                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateUsedCardCound();
            }

            //如果真的没牌了（防止异常）
            if (FightCardManager.Instance.HasCard() == false)
            {
                break;
            }

            GameObject obj = Instantiate(Resources.Load("UI/CardItem"), transform) as GameObject;
            obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1000, -700);

            string cardId = FightCardManager.Instance.DrawCard();
            Dictionary<string, string> data = GameConfigManager.Instance.GetCardById(cardId);

            CardItem item = obj.AddComponent(System.Type.GetType(data["Script"])) as CardItem;
            item.Init(data);

            cardItemList.Add(item);
        }
        //if (count > FightCardManager.Instance.cardList.Count)
        //{
        //    count = FightCardManager.Instance.cardList.Count;
        //}
        //for (int i = 0; i < count; i++)
        //{
        //    GameObject obj = Instantiate(Resources.Load("UI/CardItem"), transform) as GameObject;
        //    obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-1000, -700);
        //    //var item = obj.AddComponent<CardItem>();

        //    string cardId = FightCardManager.Instance.DrawCard();
        //    Dictionary<string, string> data = GameConfigManager.Instance.GetCardById(cardId);
        //    CardItem item = obj.AddComponent(System.Type.GetType(data["Script"])) as CardItem;
        //    item.Init(data);
        //    cardItemList.Add(item);
        //}
    }

    //更新卡牌位置
    public void UpdateCardItemPos()
    {
        float offset = 800.0f / cardItemList.Count;
        Vector2 startPos = new Vector2(-cardItemList.Count / 2.0f * offset + offset * 0.5f, -600);
        for (int i = 0; i < cardItemList.Count; i++)
        {
            cardItemList[i].GetComponent<RectTransform>().DOAnchorPos(startPos, 0.5f);
            startPos.x = startPos.x + offset;
        }
    }

    //删除卡牌物体
    public void RemoveCard(CardItem item)
    {
        AudioManager.Instance.PlayEffect("Cards/cardShove");//移除音效

        item.enabled = false;//禁用卡牌逻辑

        //添加到弃牌集合
        FightCardManager.Instance.usedCardList.Add(item.data["Id"]);

        //更新使用后卡牌数量
        UpdateUsedCardCound();

        //从集合中删除
        cardItemList.Remove(item);

        //刷新卡牌位置
        UpdateCardItemPos();

        //卡牌移到弃牌堆效果
        item.GetComponent<RectTransform>().DOAnchorPos(new Vector2(1000, -600), 0.25f);
        item.transform.DOScale(0, 0.25f);
        Destroy(item.gameObject, 1);
    }

    //删除所有卡牌
    public void RemoveAllCards()
    {
        for (int i = cardItemList.Count - 1; i >= 0; i--)
        {
            RemoveCard(cardItemList[i]);
        }
    }
}
