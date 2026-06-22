//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.Rendering;
//using UnityEngine.UI;
//using System.Linq;
//using System;


//public class MapController : UIBase
//{
//    [SerializeField] private GameObject _mapNode;
//    [SerializeField] private GameObject _modeLine;
//    private int _layerCount = 8;
//    [SerializeField] private int _MapNodeWidth = 100;
//    [SerializeField] private int _MapNodeHeight = 100;
//    [SerializeField] private int _padding = 50;
//    [SerializeField] private RectTransform _mapNodeParentRect;
//    [SerializeField] private MapNode[][] _mapNodeArray;

//    private void Awake()
//    {
//        InitMapNodeArray();
//        SubscribeEvents();
//    }

//    private void SubscribeEvents()
//    {
        
//    }
//    void OnGameStart()
//    {
//        SetView();
//        CreateMap();
//    }


//    private void InitMapNodeArray()
//    {
//        _mapNodeArray = new MapNode[_layerCount][];
//        for(int i = 0; i < _layerCount; i++)
//        {
//            int roomCount = GenerateLayerCount(i);
//            _mapNodeArray[i] = new MapNode[roomCount];
//        }
//    }

//    private int GenerateLayerCount(int layerIndex)
//    {
//        if(layerIndex == 0)
//        {
//            return UnityEngine.Random.Range(3, 5);
//        }
//        else if(layerIndex == _layerCount - 1)
//        {
//            return 1;
//        }
//        else
//        {
//            return UnityEngine.Random.Range(3, 6);
//        }
//    }
//    private void SetView()
//    {
//        var size = _mapNodeParentRect.sizeDelta;
//        size.y = _MapNodeHeight * (_layerCount - 1) * _padding * 2;
//        _mapNodeParentRect.sizeDelta = size;
//    }
//    private void CreateMap()
//    {
//        int offsetY = _padding;

//        for(int i = 0;i<_mapNodeArray.Length;i++)
//        {
//            int offsetX = -(_mapNodeArray[i].Length - 1) * _MapNodeWidth / 2;
//            for(int j = 0;j<_mapNodeArray[i].Length;j++)
//            {
//                GameObject node = Instantiate(_mapNode, _mapNodeParentRect);
//                MapNode mapNode = node.GetComponent<MapNode>();
//                _mapNodeArray[i][j] = mapNode;

//                MapNodeData mapNodeData = new MakeMapNodeData(i, j);

//                SetMapNode(mapNode, mapNodeData);


//                node.transform.localPosition = new Vector3(offsetX, offsetY);
//                node.SetActive(true);

//                offsetX += _MapNodeWidth;
//            }
//            offsetY += _MapNodeHeight;
//        }
//    }
//}
