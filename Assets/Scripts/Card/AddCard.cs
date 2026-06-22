using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//无中生有卡（抽卡效果的卡片）
public class AddCard : CardItem
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        if(TryUse())
        {
            int val = int.Parse(data["Arg0"]);//抽卡数量

            //是否有卡抽
            if(FightCardManager.Instance.HasCard())
            {
                UIManager.Instance.GetUI<FightUI>("FightUI").CreateCardItem(val);//抽卡

                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardItemPos();

                Vector3 pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 2.5f));

                PlayEffect(pos);

                //更新UI上的卡牌数量
                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardCount();

                //debug获取当前手牌数量
                int cardCountInHand = UIManager.Instance.GetUI<FightUI>("FightUI").GetCardCountInHand();//剩余牌数量
                Debug.Log("当前手牌数量" + cardCountInHand);
            }
            else
            {
                base.OnEndDrag(eventData);
            }
        }
        else
        {
            base.OnEndDrag(eventData);
        }
        
    }
}
