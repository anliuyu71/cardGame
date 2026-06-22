using System.Diagnostics;
using UnityEngine;
public class MapUI : UIBase
{
    private MapGenerate mapGenerate;
    private bool isFirstOpen = true;
    private void Awake()
    {
        UnityEngine.Debug.Log("MapUI Awake");   
        mapGenerate = GetComponentInChildren<MapGenerate>();
        
    }

    public override void Show()
    {
        base.Show();

        //有存档时加载存档
        if (SaveLoadManager.PendingLoadData != null)
        {
            LoadSaveData(SaveLoadManager.TakePendingLoadData());
            return;
        }

        //首次打开UI时生成地图
        if (isFirstOpen)
        {
            mapGenerate.InitMap();
            isFirstOpen = false;  
        }

        UnityEngine.Debug.Log("地图界面显示，生成地图");
    }

    public GameSaveData CreateSaveData()
    {
        return mapGenerate.CreateSaveData();
    }

    public void LoadSaveData(GameSaveData data)
    {
        mapGenerate.LoadSaveData(data);
        isFirstOpen = false;
    }
}
