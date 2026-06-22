using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapNode : MonoBehaviour
{
    public int x;
    public int y;

    public bool isActive;
    public bool isClicked; // 标记节点是否被点击过

    public List<int> nextLayerConnectedNodes = new List<int>();

    public RoomType roomType;

    // 前一层所有可到达该节点的节点列表
    private List<MapNode> previousLayerNodes = new List<MapNode>();
    // 同一层的所有节点
    private List<MapNode> sameLayerNodes = new List<MapNode>();

    public Image nodeImage;
    // 原始颜色
    private Color originalColor;
    // 灰色
    private Color grayColor = new Color(0.25f, 0.25f, 0.25f, 0.65f);

    public void SetMapNodeIndex(int i, int j)
    {
        x = i;
        y = j;
    }

    public void SetMapNodeType(RoomType type)
    {
        roomType = type;
        // 更换房间图标
        LoadNodeIcon(type);
    }

    //根据房间类型从文件中加载对应的图标
    private void LoadNodeIcon(RoomType type)
    {
        if (nodeImage == null)
        {
            Debug.LogWarning("nodeImage 未初始化");
            return;
        }
        string iconPath = "Icon/MapNodeIcon/";
        string iconName = "";
        switch (type)
        {
            case RoomType.Enemy:
                iconName = "Enemy";
                break;
            case RoomType.Elite:
                iconName = "Elite";
                break;
            case RoomType.Event:
                iconName = "Event";
                break;
            case RoomType.Shop:
                iconName = "Shop";
                break;
            case RoomType.Rest:
                iconName = "Rest";
                break;
            case RoomType.Treasure:
                iconName = "Treasure";
                break;
            case RoomType.Boss:
                iconName = "Boss";
                break;
            case RoomType.None:
            default:
                iconName = "None";
                break;
        }
        // 从Resources文件夹加载图片
        Sprite sprite = Resources.Load<Sprite>(iconPath + iconName);

        if (sprite != null)
        {
            nodeImage.sprite = sprite;
            Debug.Log($"成功加载房间图标: {iconPath + iconName}");
        }
        else
        {
            Debug.LogWarning($"未找到房间图标: {iconPath + iconName}");
        }
    }
    // 初始化Image组件
    public void InitImage()
    {
        nodeImage = GetComponent<Image>();
        if (nodeImage != null)
        {
            originalColor = nodeImage.color;
        }
    }

    // 添加前一层的节点关系
    public void AddPreviousLayerNode(MapNode node)
    {
        if (!previousLayerNodes.Contains(node))
        {
            previousLayerNodes.Add(node);
        }
    }
    // 添加同一层的节点关系
    public void AddSameLayerNode(MapNode node)
    {
        if (!sameLayerNodes.Contains(node) && node != this)
        {
            sameLayerNodes.Add(node);
        }
    }

    // 判断当前节点是否可以被点击
    public bool CanBeClicked()
    {
        // 如果已经被点击过了，就不能再点击了
        if(isClicked)
        {
            return false;
            Debug.Log("该节点已被点击过");
        }
        // 检查同一层是否有其他节点已被点击
        foreach (var sameNode in sameLayerNodes)
        {
            if (sameNode.isClicked)
            {
                Debug.Log($"同一层的节点 [{sameNode.x},{sameNode.y}] 已被点击，无法点击");
                return false;
            }
        }
        // 如果是第一层节点（x == 0），则可以点击
        if (x == 0)
        {
            return true;
        }

        // 如果前一层有任何节点被点击过，则当前节点可以点击
        foreach (var previousNode in previousLayerNodes)
        {
            if (previousNode.isClicked)
            {
                return true;
            }
        }

        Debug.Log($"节点 [{x},{y}] 的前置节点未完成，无法点击");
        return false;
    }
    // 将节点变成灰色（不可点击状态）
    public void SetGray()
    {
        if (nodeImage != null)
        {
            nodeImage.color = grayColor;
        }
    }
    // 恢复节点颜色
    public void SetNormal()
    {
        if (nodeImage != null)
        {
            nodeImage.color = originalColor;
        }
    }

    // 添加点击事件处理
    public void OnNodeClicked()
    {
        // 判断节点是否可以点击
        if (!CanBeClicked())
        {
            return;
        }

        // 标记当前节点为已点击
        isClicked = true;
        // 当前节点变成灰色
        SetGray();
        // 同层的其他节点也变成灰色
        foreach (var sameNode in sameLayerNodes)
        {
            sameNode.SetGray();
        }

        //EnterEnemyBattle();

        switch (roomType)
        {
            case RoomType.Enemy:
                EnterEnemyBattle();
                break;
            case RoomType.Elite:
                // TODO: 精英房间逻辑
                EnterEnemyBattle();//暂时借用普通怪的逻辑
                break;
        //    case RoomType.Event:
        //        // TODO: 事件房间逻辑
        //        break;
        //    case RoomType.Shop:
        //        // TODO: 商店房间逻辑
        //        break;
            case RoomType.Rest:
                EnterRest();
                break;
            //    case RoomType.Treasure:
            //        // TODO: 宝藏房间逻辑
            //        break;
            case RoomType.Boss:
                EnterBossBattle();
                break;
        }
        UIManager.Instance.HideUI("MapUI");
    }
    // Enemy 房间战斗逻辑
    private void EnterEnemyBattle()
    {
        // 随机选择一个关卡ID (10001, 10002, 10003)
        string[] levelIds = { "10001", "10002", "10003", "10004" };
        string randomLevelId = levelIds[Random.Range(0, levelIds.Length)];

        // 进入战斗，传入随机选择的关卡ID
        FightManager.Instance.ChangeType(FightType.Init, randomLevelId);
    }
    private void EnterRest()
    {
        //打开休息UI
        UIManager.Instance.ShowUI<RestChoiceUI>("RestChoiceUI");
    }
    private void EnterBossBattle()
    {
        // 传递Boss房间类型
        FightManager.Instance.CurrentRoomType = RoomType.Boss;
        //进入boss战斗，先用10003代替
        FightManager.Instance.ChangeType(FightType.Init, "10003");
    }

}

public enum RoomType
{
    None,
    Enemy,
    Elite,
    Event,
    Shop,
    Rest,
    Treasure,
    Boss
}
