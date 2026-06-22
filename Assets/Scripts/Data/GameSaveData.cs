using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public int maxHp;
    public int curHp;
    public int currentLayer;
    public List<string> cardList = new List<string>();
    public List<MapNodeSaveData> mapNodes = new List<MapNodeSaveData>();
    //unity的json不能保存二维数组，所以把 MapNode[,] 展平成 List<MapNodeSaveData>
}

[Serializable]
public class MapNodeSaveData
{
    public int x;
    public int y;
    public bool isActive;
    public bool isClicked;
    public int roomType;
    public float posX;
    public float posY;
    public float rotationZ;
    public List<int> nextLayerConnectedNodes = new List<int>();
}
