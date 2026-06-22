using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicCostCard : AttackCardItem
{

    public override int GetCost()
    {
        int baseCost = 3;

        int blue = FightManager.Instance.CurPowerCount_blue;
        int green = FightManager.Instance.CurPowerCount_green;

        int finalCost = baseCost - blue + green;

        return Mathf.Max(0, finalCost);
    }
    protected override void UseCardEffect(Enemy enemy)
    {
        base.UseCardEffect(enemy);
    }
}
