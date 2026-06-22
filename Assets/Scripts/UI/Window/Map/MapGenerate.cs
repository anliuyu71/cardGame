using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MapGenerate : MonoBehaviour
{
    [Header("Reference")]
    //地图房间预制体
    [SerializeField]
    private GameObject nodePrefab;
    //房间连接线预制体
    [SerializeField]
    private GameObject linePrefab;
    //地图节点父容器 -- 调整位置大小以契合scroll view
    [SerializeField]
    private RectTransform mapNodeParentRect;
    //地图节点Size
    [SerializeField]
    private Vector2Int nodeSize;
    //地图节点随机偏移量
    [SerializeField]
    private Vector2Int nodeOffset;
    //地图节点角度随机偏移量
    [SerializeField]
    private int nodeAnglesOffset;
    [SerializeField]
    private Vector2Int padding;

    [Header("Map Node Database")]
    [SerializeField]
    private MapData mapData;

    private Vector2Int _layerCount;
    private MapNode[,] _mapNodeArray;

    private System.Random _mapRandom;

    private void Initialize()
    {
        Debug.Log("MapManager.Instance = " + MapManager.Instance);

        // 检查单例
        if (RandomUtility.Instance == null)
        {
            Debug.LogError("RandomUtility.Instance 是空的！请检查单例是否初始化。");
            //return;
        }
        //打补丁：如果单例未正确初始化，使用默认的随机数生成器
        if (RandomUtility.Instance == null)
        {
            _mapRandom = new System.Random();
        }
        else
        {
            _mapRandom = RandomUtility.Instance.GetRandomGenerator(ModuleType.Map);
        }

        // 检查配置数据
        if (mapData == null)
        {
            Debug.LogError("mapData 未在 Inspector 中赋值！");
            return;
        }
        _layerCount = mapData.layerCount;

        // 初始化数组
        _mapNodeArray = new MapNode[_layerCount.x, _layerCount.y];
        ////从种子管理器获取随机数生成器
        //_mapRandom = RandomUtility.Instance.GetRandomGenerator(ModuleType.Map);

        ////从地图数据中获取层数
        //_layerCount = mapData.layerCount;

        ////初始化地图节点数组
        //_mapNodeArray = new MapNode[_layerCount.x, _layerCount.y];
    }

    public void GenerateMap()
    {

        // 初始化地图生成器
        Initialize();

        // 创建地图房间
        CreateMap();

        // 检查生成的节点
        //for (int i = 0; i < _mapNodeArray.GetLength(0); i++)
        //{
        //    for (int j = 0; j < _mapNodeArray.GetLength(1); j++)
        //    {
        //        var node = _mapNodeArray[i, j];
        //        var rect = node.GetComponent<RectTransform>();
        //        Debug.Log($"Node[{i},{j}] - Active: {node.gameObject.activeSelf}, " +
        //            $"AnchoredPos: {rect.anchoredPosition}, isActive: {node.isActive}");
        //    }
        //}

        // 随机生成路线
        GenerateRouteLoop();

        // 删除未相连的房间
        DeleteInactiveNode();

        // 新增：建立节点之间的关系（用于点击逻辑）
        SetNodeRelationships();
        // 检查激活后的节点
        //Debug.Log("=== 激活后 ===");
        //for (int i = 0; i < _mapNodeArray.GetLength(0); i++)
        //{
        //    for (int j = 0; j < _mapNodeArray.GetLength(1); j++)
        //    {
        //        var node = _mapNodeArray[i, j];
        //        Debug.Log($"Node[{i},{j}] - Active: {node.gameObject.activeSelf}, isActive: {node.isActive}");
        //    }
        //}

        // 设置房间连接线可视化
        SetNodeLineVisual();

        MapManager.Instance.SetMapData(_mapNodeArray);

        CalculateContentSize();
    }

    /// <summary>
    /// 建立节点之间的前后关系和同层关系
    /// </summary>
    private void SetNodeRelationships()
    {
        // 第一步：建立前后层关系
        for (int i = 1; i < _mapNodeArray.GetLength(0); i++)
        {
            for (int j = 0; j < _mapNodeArray.GetLength(1); j++)
            {
                var currentNode = _mapNodeArray[i, j];

                // 如果当前节点不活跃，跳过
                if (currentNode == null || !currentNode.isActive)
                    continue;
                // 找到前一层所有能连接到当前节点的节点
                for (int k = 0; k < _mapNodeArray.GetLength(1); k++)
                {
                    var previousNode = _mapNodeArray[i - 1, k];

                    // 如果前一层节点不活跃，跳过
                    if (previousNode == null || !previousNode.isActive)
                        continue;
                    // 检查前一层节点是否连接到当前节点
                    if (previousNode.nextLayerConnectedNodes.Contains(j))
                    {
                        currentNode.AddPreviousLayerNode(previousNode);
                    }
                }
            }
        }
        // 第二步：建立同层关系
        for (int i = 0; i < _mapNodeArray.GetLength(0); i++)
        {
            for (int j = 0; j < _mapNodeArray.GetLength(1); j++)
            {
                var currentNode = _mapNodeArray[i, j];

                if (currentNode == null || !currentNode.isActive)
                    continue;
                // 为当前节点添加同层的其他节点
                for (int k = 0; k < _mapNodeArray.GetLength(1); k++)
                {
                    if (k == j) continue; // 跳过自己
                    var sameLayerNode = _mapNodeArray[i, k];
                    if (sameLayerNode != null && sameLayerNode.isActive)
                    {
                        currentNode.AddSameLayerNode(sameLayerNode);
                    }
                }
            }
        }
        Debug.Log("节点关系建立完成");
    }
    private void CalculateContentSize()
    {
        if (mapNodeParentRect == null) return;

        // 根据地图层数和节点大小计算
        float width = _layerCount.x * nodeSize.x + padding.x * 2;
        float height = _layerCount.y * nodeSize.y + padding.y * 2;

        mapNodeParentRect.sizeDelta = new Vector2(width, height);

        Debug.Log($"Content Size: {width} x {height}");
    }


    #region 设置地图视图

    private void CreateMap()
    {

        //var nodeObj = Instantiate(nodePrefab, mapNodeParentRect);
        //var nodetest = nodeObj.GetComponent<MapNode>();

        //Debug.Log("nodeObj = " + nodeObj);
        //Debug.Log("node = " + nodetest);

        //if (nodetest == null)
        //{
        //    Debug.LogError("❗nodePrefab 上没有挂 MapNode 脚本！");
        //}
        Debug.Log("layerCount:" + _layerCount);
        Debug.Log("nodeSize" + nodeSize);
        var offsetX = padding.x - (_layerCount.x * nodeSize.x) / 2 + padding.x * 2;

        for (var i = 0; i < _mapNodeArray.GetLength(0); i++)
        {
            var offsetY = -((_layerCount.y - 1) * nodeSize.y) / 2;
            for (var j = 0; j < _mapNodeArray.GetLength(1); j++)
            {
                var node = Instantiate(nodePrefab, mapNodeParentRect).GetComponent<MapNode>();
                node.transform.rotation = Quaternion.Euler(0, 0, Random.Range(-nodeAnglesOffset, nodeAnglesOffset));
                _mapNodeArray[i, j] = node;

                node.SetMapNodeIndex(i, j);

                // 新增：初始化Image组件
                node.InitImage();

                var roomOffsetY = offsetY + Random.Range(-nodeOffset.x, nodeOffset.x);
                float roomOffsetX;

                if (i != 0 && i != _layerCount.x - 1)
                {
                    roomOffsetX = offsetX + Random.Range(-nodeOffset.y, nodeOffset.y);
                }
                else
                {
                    roomOffsetX = offsetX;
                }

                //node.transform.localPosition = new Vector3(roomOffsetX, roomOffsetY);
                RectTransform rect = node.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(roomOffsetX, roomOffsetY);
                node.gameObject.SetActive(false);

                //新增：为节点按钮添加点击事件
                Button nodeButton = node.GetComponent<Button>();
                if (nodeButton != null)
                {
                    nodeButton.onClick.AddListener(() => node.OnNodeClicked());
                }

                offsetY += nodeSize.y;
            }

            offsetX += nodeSize.x;
        }
    }

    #endregion

    #region 设置房间连接

    private void GenerateRouteLoop()
    {
        var originRoomList = new List<int>();
        var repetitionCount = mapData.repetitionCount;
        //重复生成多条路径，增加地图的丰富度。比如重复3次，就会生成3条从第一层到最后一层的路径。
        //每次生成路径时，都会随机选一个起点房间（第一层的某个房间），然后按照规则随机生成一条完整的路径，直到最后一层。这样就能保证每次地图都有多条不同的路线可供玩家选择。
        for (var i = 0; i < repetitionCount; i++)
        {
            //记录所有选出来的房间
            var originRoom = _mapRandom.Next(0, repetitionCount);
            if (i == 1)
            {
                var safetyCounter = 0;
                //避免第二条路径和第一条路径完全从同一个起点开始，增加路线分散度。
                //如果“第二个房间”和“第一个房间一样”，就一直重新抽，最多抽100次
                while (originRoom == originRoomList[0] && safetyCounter < 100)
                {
                    originRoom = _mapRandom.Next(0, repetitionCount);
                    safetyCounter++;
                }

                if (safetyCounter >= 100) originRoom = originRoomList[0];
            }

            originRoomList.Add(originRoom);
            SetRoute(originRoom);
        }
    }
    //从第一层的某个房间开始，按照规则随机生成一条完整的路径，直到最后一层。每次生成路径时，都会随机选一个起点房间（第一层的某个房间），
    //然后按照规则随机生成一条完整的路径，直到最后一层。这样就能保证每次地图都有多条不同的路线可供玩家选择。
    private void SetRoute(int originRoom)
    {
        var currentRoom = originRoom;

        var currentRoomType = RoomType.None;

        //遍历每一层，每一层都要选中一个节点
        for (var i = 0; i < _mapNodeArray.GetLength(0); i++)
        {
            //当前路径在第 i 层的某个房间
            var currentNode = _mapNodeArray[i, currentRoom];
            currentNode.isActive = true;

            var previousRoomType = currentRoomType;
            currentRoomType = SetRoomType(i, previousRoomType);//根据当前层数和前一个房间类型，随机生成一个新的房间类型，有的地方有约束

            // 设置新的房间类型
            currentNode.SetMapNodeType(currentRoomType);

            // 如果已经是最后一层，不需要设置下一个连接点
            if (i >= _mapNodeArray.GetLength(0) - 1)
                break;

            //设置可走范围，默认可以去任意房间
            var minIndex = 0;
            var maxIndex = _layerCount.y - 1;

            // 检查前一层节点约束 (只在i>0时有效)，左边那个房间如果已经规定了连接范围，那么不能选太小的房间，比如左边节点只能连 [2,3,4]，那么不能连接0，1
            if (currentRoom > 0)
            {
                var previousNode = _mapNodeArray[i, currentRoom - 1];
                if (previousNode.nextLayerConnectedNodes.Count > 0)
                    minIndex = previousNode.nextLayerConnectedNodes.Max();
            }

            // 检查下一层节点约束，不要超过它的最小允许连接
            if (currentRoom < _layerCount.y - 1) // 确保下一层和下下层都存在
            {
                var nextNode = _mapNodeArray[i, currentRoom + 1];
                if (nextNode.nextLayerConnectedNodes.Count > 0) maxIndex = nextNode.nextLayerConnectedNodes.Min();
            }

            //路径不能跳太远，只能缓慢移动
            minIndex = Mathf.Max(minIndex, currentRoom - 1);
            maxIndex = Mathf.Min(maxIndex, currentRoom + 1);

            var nextRoomIndex = _mapRandom.Next(minIndex, maxIndex + 1);

            //记录连接关系，从当前房间节点里取出“下一层可连接的房间列表”，如果目标房间还没有被记录进去，就把这个目标房间加入列表。
            var nextLayerConnectedNodes = currentNode.nextLayerConnectedNodes;
            if (!nextLayerConnectedNodes.Contains(nextRoomIndex)) nextLayerConnectedNodes.Add(nextRoomIndex);

            currentRoom = nextRoomIndex;
        }
    }

    private void DeleteInactiveNode()
    {
        foreach (var node in _mapNodeArray)
        {
            if (!node) continue;
            node.gameObject.SetActive(node.isActive);
        }
    }

    //创建节点之间可以连线的逻辑
    private void SetNodeLineVisual()
    {
        // 遍历每一层的每个节点，找到它连接的下一层节点，根据它们的位置生成连线
        for (var i = 0; i < _mapNodeArray.GetLength(0) - 1; i++)
        {
            for (var j = 0; j < _mapNodeArray.GetLength(1); j++)
            {
                var node = _mapNodeArray[i, j];
                if (node == null || !node.isActive) continue;

                Vector2 startPosition = node.GetComponent<RectTransform>().anchoredPosition;
                if (node.nextLayerConnectedNodes.Count <= 0) continue;

                var connectedNodes = node.nextLayerConnectedNodes;
                foreach (var t in connectedNodes)
                {
                    var connectedNode = _mapNodeArray[i + 1, t];
                    if (connectedNode == null) continue;

                    Vector2 endPosition = connectedNode.GetComponent<RectTransform>().anchoredPosition;
                    //Vector2 endPosition = connectedNode.transform.localPosition;

                    var lineInstance = Instantiate(linePrefab, mapNodeParentRect);
                    lineInstance.SetActive(true);

                    SetNodeLinePosition(lineInstance, startPosition, endPosition);
                }
            }
        }
    }
    //真正连线的地方
    private void SetNodeLinePosition(GameObject lineInstance, Vector2 startPosition, Vector2 endPosition)
    {
        var rectTransform = lineInstance.GetComponent<RectTransform>();
        rectTransform.localPosition = (startPosition + endPosition) / 2;

        var size = rectTransform.sizeDelta;
        size.x = Vector2.Distance(startPosition, endPosition) - 70;
        rectTransform.sizeDelta = size;

        var direction = endPosition - startPosition;
        rectTransform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }

    #endregion

    #region 随机房间类型

    private RoomType SetRoomType(int layerIndex, RoomType previousRoomType)
    {
        switch (layerIndex)
        {
            // 1. 处理固定类型层级
            case 0:
                return RoomType.Enemy;
            case 7:
                return RoomType.Rest;
        }

        if (layerIndex == _layerCount.x - 1) return RoomType.Boss;
        if (layerIndex == _layerCount.x - 2) return RoomType.Rest;


        // 2. 确定当前层级的限制条件
        var excludedTypes = new List<RoomType> { RoomType.None };
        var avoidDuplicates = previousRoomType != RoomType.Enemy && previousRoomType != RoomType.Event;

        switch (layerIndex)
        {
            case 1:
                excludedTypes.AddRange(new[] { RoomType.Shop, RoomType.Elite, RoomType.Rest });
                break;
            // 2-5层不要精英、休息点
            case > 1 and < 6:
                excludedTypes.AddRange(new[] { RoomType.Elite, RoomType.Rest });
                break;
            default:
                {
                    if (layerIndex == _layerCount.x - 2)
                        excludedTypes.Add(RoomType.Rest);
                    break;
                }
        }

        // 3. 生成符合条件的节点类型
        return GetValidNodeType(previousRoomType, excludedTypes, avoidDuplicates);
    }

    private RoomType GetValidNodeType(RoomType previousType, List<RoomType> excludedTypes,
        bool avoidDuplicates)
    {
        const int maxAttempts = 100;
        var attempts = 0;
        RoomType nodeType;

        do
        {
            nodeType = mapData.GetRandomMapNodeType(_mapRandom).NodeType;
            attempts++;

            // 如果尝试次数过多，返回Enemy作为默认类型
            if (attempts >= maxAttempts) return RoomType.Enemy;

            // 检查是否符合条件：不在排除列表中，且不重复（如需要）
        } while (excludedTypes.Contains(nodeType) ||
                 (avoidDuplicates && nodeType == previousType));

        return nodeType;
    }

    #endregion

    public void InitMap()
    {
        GenerateMap();
    }

    /// <summary>
    /// 它让地图节点类型、位置、连线、已点击状态都从 JSON 恢复，而不是重新随机生成。
    /// </summary>
    #region 存档相关
    //存储当前地图所有的节点信息，包括类型、位置、连接关系、已点击状态等保存
    public GameSaveData CreateSaveData()
    {
        GameSaveData data = new GameSaveData();
        data.currentLayer = -1;

        for (int i = 0; i < _mapNodeArray.GetLength(0); i++)
        {
            for (int j = 0; j < _mapNodeArray.GetLength(1); j++)
            {
                MapNode node = _mapNodeArray[i, j];
                if (node == null)
                    continue;

                RectTransform rect = node.GetComponent<RectTransform>();

                MapNodeSaveData nodeData = new MapNodeSaveData();
                nodeData.x = node.x;
                nodeData.y = node.y;
                nodeData.isActive = node.isActive;
                nodeData.isClicked = node.isClicked;
                nodeData.roomType = (int)node.roomType;
                nodeData.posX = rect.anchoredPosition.x;
                nodeData.posY = rect.anchoredPosition.y;
                nodeData.rotationZ = node.transform.eulerAngles.z;
                nodeData.nextLayerConnectedNodes = new List<int>(node.nextLayerConnectedNodes);

                if (node.isClicked && node.x > data.currentLayer)
                    data.currentLayer = node.x;

                data.mapNodes.Add(nodeData);
            }
        }

        return data;
    }
    //把存档数据重新还原成运行时地图。它让地图节点类型、位置、连线、已点击状态都从 JSON 恢复，而不是重新随机生成。
    public void LoadSaveData(GameSaveData data)
    {
        ClearRuntimeMap();

        Initialize();
        CreateMap();

        foreach (MapNodeSaveData nodeData in data.mapNodes)
        {
            MapNode node = _mapNodeArray[nodeData.x, nodeData.y];

            node.isActive = nodeData.isActive;
            node.isClicked = nodeData.isClicked;
            node.nextLayerConnectedNodes = new List<int>(nodeData.nextLayerConnectedNodes);
            node.SetMapNodeType((RoomType)nodeData.roomType);

            RectTransform rect = node.GetComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(nodeData.posX, nodeData.posY);
            node.transform.rotation = Quaternion.Euler(0, 0, nodeData.rotationZ);
        }

        DeleteInactiveNode();
        SetNodeRelationships();
        ApplyLoadedNodeVisual();
        SetNodeLineVisual();

        //最后重新同步给 MapManager
        MapManager.Instance.SetMapData(_mapNodeArray);
        CalculateContentSize();
    }
    //在读档前，把场景里当前正在显示的地图节点和连线清干净。
    private void ClearRuntimeMap()
    {
        for (int i = mapNodeParentRect.childCount - 1; i >= 0; i--)
        {
            GameObject child = mapNodeParentRect.GetChild(i).gameObject;

            if (child == linePrefab)
                continue;

            Destroy(child);
        }

        if (linePrefab != null)
            linePrefab.SetActive(false);
    }
    //根据读档数据设置节点的视觉状态，比如被点击过的节点变灰，未点击过的节点保持正常。
    private void ApplyLoadedNodeVisual()
    {
        List<int> clickedLayers = new List<int>();

        foreach (MapNode node in _mapNodeArray)
        {
            if (node != null && node.isClicked && !clickedLayers.Contains(node.x))
                clickedLayers.Add(node.x);
        }

        foreach (MapNode node in _mapNodeArray)
        {
            if (node == null || !node.isActive)
                continue;

            if (clickedLayers.Contains(node.x))
                node.SetGray();
            else
                node.SetNormal();
        }
    }

    #endregion
}
