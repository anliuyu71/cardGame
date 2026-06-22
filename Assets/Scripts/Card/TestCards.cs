using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestCards : AttackCardItem
{
    protected override void UseCardEffect(Enemy enemy)
    {
        base.UseCardEffect(enemy);
        //播放特效
        PlayEffect(enemy.transform.position);

        //打击音效
        AudioManager.Instance.PlayEffect("Effect/sword");
        //敌人受伤
        int val = int.Parse(data["Arg0"]);
        enemy.Hit(val);
    }
}
