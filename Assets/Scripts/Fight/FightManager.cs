using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FightType
{
    None,
    Init,
    Player, //玩家回合
    Enemy,  //敌人回合
    Win,
    Loss
}

/// <summary>
/// 战斗管理器
/// </summary>
public class FightManager : MonoBehaviour
{
    public static FightManager Instance;
    public RoomType CurrentRoomType { get; set; }

    // 添加这个字段来存储当前关卡ID
    public string CurrentLevelId { get; set; }

    public FightUnit fightUnit;//战斗单元

    public int MaxHp;//最大生命指
    public int CurHp;//当前生命值

    public int MaxPowerCount; //最大能量值，使用卡牌消耗能力，后续可能会变成多种能量
    public int CurPowerCount; //当前能量值

    public int MaxPowerCount_red;
    public int CurPowerCount_red;

    public int MaxPowerCount_bule;
    public int CurPowerCount_blue;

    public int MaxPowerCount_green;
    public int CurPowerCount_green;

    public int DefenseCount;//防御值

    //初始化
    public void Init()
    {
        MaxHp = RoleManager.Instance.MaxHp;
        CurHp = RoleManager.Instance.CurHp;

        MaxPowerCount = 3;
        CurPowerCount = 3;

        MaxPowerCount_red = 3;
        CurPowerCount_red = 3;

        MaxPowerCount_bule = 3;
        CurPowerCount_blue = 3;

        MaxPowerCount_green = 3;
        CurPowerCount_green = 3;
        DefenseCount = 10;
        
    }

    private void Awake()
    {
        Instance = this;        
    }
    //切换战斗类型
    public void ChangeType(FightType type)
    {
        switch (type)
        {
            case FightType.None:
                break;
            case FightType.Init:
                fightUnit = new FightInit();
                break;
            case FightType.Player:
                fightUnit = new Fight_PlayerTurn();
                break;
            case FightType.Enemy:
                fightUnit = new Fight_EnemyTurn();
                break;
            case FightType.Win:
                fightUnit = new Fight_Win();
                break;
            case FightType.Loss:
                fightUnit = new Fight_Loss();
                break;
        }
        fightUnit.Init();//初始化
    }
    //重载方法，支持传入关卡ID
    public void ChangeType(FightType type, string levelId)
    {
        // 设置关卡ID
        if (!string.IsNullOrEmpty(levelId))
        {
            CurrentLevelId = levelId;
        }
        switch (type)
        {
            case FightType.None:
                break;
            case FightType.Init:
                fightUnit = new FightInit();
                break;
            case FightType.Player:
                fightUnit = new Fight_PlayerTurn();
                break;
            case FightType.Enemy:
                fightUnit = new Fight_EnemyTurn();
                break;
            case FightType.Win:
                fightUnit = new Fight_Win();
                break;
            case FightType.Loss:
                fightUnit = new Fight_Loss();
                break;
        }
        fightUnit.Init();//初始化
    }

    //玩家受伤逻辑
    public void GetPlayerHit(int hit)
    {
        //先扣除防御值
        if(DefenseCount>=hit)
        {
            DefenseCount-=hit;
        }
        else
        {
            hit = hit - DefenseCount;
            DefenseCount = 0;
            CurHp -= hit;
            if(CurHp<=0)
            {
                CurHp = 0;
                //切换到失败状态
                ChangeType(FightType.Loss);
            }
        }

        //更新界面
        UIManager.Instance.GetUI<FightUI>("FightUI").UpdateHp();
        UIManager.Instance.GetUI<FightUI>("FightUI").UpdateDefense();


    }


    private void Update()
    {
        if(fightUnit!=null)
            fightUnit.OnUpdate();
    }
}
