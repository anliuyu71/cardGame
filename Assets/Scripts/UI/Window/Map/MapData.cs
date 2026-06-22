using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Map/MapData")]
public class MapData : ScriptableObject
{
    // 地图大小（x=层数，y=每层节点数）
    public Vector2Int layerCount = new Vector2Int(8, 5);

    // 路径生成次数（路径条数）
    public int repetitionCount = 3;

    // 所有可能的房间类型
    public List<MapNodeData> nodeDatas;

    public MapNodeData GetRandomMapNodeType(System.Random random)
    {
        int index = random.Next(0, nodeDatas.Count);
        return nodeDatas[index];
    }
}