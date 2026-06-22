using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleAttacks : AttackCardItem
{
    protected override void UseCardEffect(Enemy enemy)
    {
        StartCoroutine(MultipleAttackCoroutine(enemy));
    }
    IEnumerator MultipleAttackCoroutine(Enemy enemy)
    {
       
        while (FightManager.Instance.CurPowerCount_red > 0)
        {
            FightManager.Instance.CurPowerCount_red -= 1;
            UIManager.Instance.GetUI<FightUI>("FightUI").UpdatePower();

            //播放特效
            PlayEffect(enemy.transform.position);

            //打击音效
            AudioManager.Instance.PlayEffect("Effect/sword");

            //敌人受伤
            int val = int.Parse(data["Arg0"]);
            enemy.Hit(val);

            yield return new WaitForSeconds(0.15f);
        }
    }
}
