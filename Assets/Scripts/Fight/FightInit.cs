using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//卡牌战斗初始化
public class FightInit : FightUnit
{
    public override void Init()
    {
        //初始化战斗数值
        FightManager.Instance.Init();
        //切换战斗BGM
        AudioManager.Instance.PlayBGM("battle");

        //敌人生成
        //EnemyManager.Instance.LoadRes("10003");//这里读取关卡3的敌人信息，可用自由选择
        //敌人生成 - 使用动态的关卡ID
        string levelId = FightManager.Instance.CurrentLevelId ?? "10003"; // 默认值为"10003"，在MapNode中创建节点的时候分配随机ID再传进来
        EnemyManager.Instance.LoadRes(levelId);
        //初始化战斗卡片
        FightCardManager.Instance.Init();
        //显示战斗界面
        UIManager.Instance.ShowUI<FightUI>("FightUI");
        //切换到玩家回合
        FightManager.Instance.ChangeType(FightType.Player);
    }
    public override void OnUpdate()
    {
        base.OnUpdate();
    }

}
