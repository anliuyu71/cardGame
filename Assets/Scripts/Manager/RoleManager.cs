using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//用户信息管理器（拥有的卡牌信息 金币等）
public class RoleManager 
{
    public static RoleManager Instance = new RoleManager();

    //设置最大生命
    public int MaxHp = 10;
    public int CurHp = 10;
    private void Awake()
    {
        Instance = this;
    }

    public List<string> cardList;//存储拥有的卡牌ID列表
    public void Init()
    {
        cardList = new List<string>();

        //测试卡
        cardList.Add("1111");

        //四张攻击卡 四张防御卡 两张效果卡
        cardList.Add("1000");
        cardList.Add("1000");
        cardList.Add("1000");
        cardList.Add("1006");
        cardList.Add("1007");

        cardList.Add("1001");
        cardList.Add("1001");
        cardList.Add("1001");
        cardList.Add("1001");

        cardList.Add("1002");
        cardList.Add("1002");

        cardList.Add("1003");
        cardList.Add("1004");
        cardList.Add("1005");
        cardList.Add("1008");


    }
    //增加生命上限
    public void IncreaseMaxHp(int amount)
    {
        MaxHp += amount;
        CurHp += amount;  // 同时增加当前生命
    }
    public void RestoreMaxHp()
    {
        CurHp = MaxHp;
    }
}
