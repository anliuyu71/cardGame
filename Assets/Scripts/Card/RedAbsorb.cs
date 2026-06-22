using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class RedAbsorb : CardItem
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (TryUse())
        {
            int count = FightManager.Instance.CurPowerCount + FightManager.Instance.CurPowerCount_blue + FightManager.Instance.CurPowerCount_green;//当前能量总数

            FightManager.Instance.CurPowerCount_red += count;//增加红能量
            FightManager.Instance.CurPowerCount = 0;//无色能量清零
            FightManager.Instance.CurPowerCount_blue = 0;//蓝能量清零
            FightManager.Instance.CurPowerCount_green = 0;//绿能量清零

            Vector3 pos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 2.5f));

            PlayEffect(pos);

            //刷新能量文本
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdatePower();

        }
        else
        {
            base.OnEndDrag(eventData);
        }
    }
}
