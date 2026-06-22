using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 胜利
public class Fight_Win : FightUnit
{
    override public void Init()
    {
        // 检查是否是Boss战斗
        if (FightManager.Instance.CurrentRoomType == RoomType.Boss)
        {
            // Boss被击败，显示游戏胜利UI
            DOVirtual.DelayedCall(0.3f, () =>
            {
                UIManager.Instance.CloseUI("FightUI");


                //TODO: 打开胜利UI
                UIManager.Instance.ShowUI<VictoryUI>("VictoryUI");
            });

            Debug.Log("Boss战斗胜利！游戏通关！");
        }
        else
        {
            // 使用 DOTween 的延迟
            DOVirtual.DelayedCall(0.3f, () =>
            {
            UIManager.Instance.CloseUI("FightUI");
            UIManager.Instance.ShowUI<MapUI>("MapUI");
            UIManager.Instance.ShowUI<RewardUI>("RewardUI");
            });
            AudioManager.Instance.PlayBGM("bgm1");
            Debug.Log("战斗胜利");
        }
    }
   
}
