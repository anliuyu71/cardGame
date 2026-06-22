using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 玩家回合
public class Fight_PlayerTurn : FightUnit
{
    public override void Init()
    {
        Debug.Log("切换到玩家回合");
        UIManager.Instance.ShowTip("玩家回合", Color.green, delegate ()
        {
            //回复行动力
            RestoreEnergy();


            //卡堆已经没有卡 重新初始化
            if (FightCardManager.Instance.HasCard()==false)
            {
                FightCardManager.Instance.Init();
                //更新弃牌堆数量
                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateUsedCardCound();
            }

            //抽牌
            Debug.Log("抽牌");
            UIManager.Instance.GetUI<FightUI>("FightUI").CreateCardItem(4);//抽4张
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardItemPos();

            //更新卡牌数
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardCount();
        });
    }
    public void RestoreEnergy()
    {
        FightManager.Instance.CurPowerCount = FightManager.Instance.MaxPowerCount;
        FightManager.Instance.CurPowerCount_red = FightManager.Instance.MaxPowerCount_red;
        FightManager.Instance.CurPowerCount_blue = FightManager.Instance.MaxPowerCount_bule;
        FightManager.Instance.CurPowerCount_green = FightManager.Instance.MaxPowerCount_green;
        UIManager.Instance.GetUI<FightUI>("FightUI").UpdatePower();
    }
    public override void OnUpdate()
    {
        
    }
}
