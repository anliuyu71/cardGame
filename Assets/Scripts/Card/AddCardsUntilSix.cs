using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AddCardsUntilSix : CardItem
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (TryUse())
        {
            //获取当前手牌数量
            int cardCountInHand = UIManager.Instance.GetUI<FightUI>("FightUI").GetCardCountInHand();

            int needDraw = 6 - cardCountInHand;

            //如果已经 >= 6，就不抽
            if (needDraw <= 0)
            {
                return;
            }

            //是否有卡抽
            if (FightCardManager.Instance.HasCard())
            {
                UIManager.Instance.GetUI<FightUI>("FightUI").CreateCardItem(needDraw);//抽到6张

                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardItemPos();

                Vector3 pos = Camera.main.ScreenToWorldPoint(
                    new Vector3(Input.mousePosition.x, Input.mousePosition.y, 2.5f)
                );

                PlayEffect(pos);

                //更新UI上的卡牌数量
                UIManager.Instance.GetUI<FightUI>("FightUI").UpdateCardCount();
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
