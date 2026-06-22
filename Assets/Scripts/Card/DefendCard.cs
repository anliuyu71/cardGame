using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//防御卡（加护盾效果）
public class DefendCard : CardItem
{
    public override void OnEndDrag(PointerEventData eventData)
    {
        if (TryUse())
        {

            //使用效果
            int var = int.Parse(data["Arg0"]);

            //播放使用后的声音（每张卡使用后的声音可能不一样）
            AudioManager.Instance.PlayEffect("Effect/healspell");//这一步可以在Excel中编写音效路径, 在CardItem中根据路径播放音效

            //增加防御力
            FightManager.Instance.DefenseCount += var;
            //刷新防御文本
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdateDefense();

            Vector3 pos = Camera.main.transform.position;
            pos.y = 0;
            PlayEffect(pos);
        }
        else
        {
            base.OnEndDrag(eventData);
        }
    }
}
