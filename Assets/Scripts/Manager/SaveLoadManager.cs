using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveLoadManager
{
    public static GameSaveData PendingLoadData { get; private set; }

    private static string SavePath
    {
        //get { return Path.Combine(Application.persistentDataPath, "save.json"); }//unity默认的持久化路径

        //改为在项目目录下的 Save 文件夹中保存，方便调试和查看存档文件
        get
        {
            string dir = Path.Combine(Application.dataPath, "../Save");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            return Path.Combine(dir, "save.json");
        }
    }

    public static bool HasSave()
    {
        return File.Exists(SavePath);
    }

    public static void SaveGame()
    {
        MapUI mapUI = UIManager.Instance.GetUI<MapUI>("MapUI");
        if (mapUI == null)
        {
            Debug.LogError("保存失败：当前没有 MapUI，无法读取地图数据");
            return;
        }

        if (FightManager.Instance != null)
        {
            RoleManager.Instance.MaxHp = FightManager.Instance.MaxHp;
            RoleManager.Instance.CurHp = FightManager.Instance.CurHp;
        }

        GameSaveData data = mapUI.CreateSaveData();
        data.maxHp = RoleManager.Instance.MaxHp;
        data.curHp = RoleManager.Instance.CurHp;
        data.cardList = new List<string>(RoleManager.Instance.cardList);

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Debug.Log("游戏已保存：" + SavePath);
    }

    public static bool PrepareLoad()
    {
        if (!HasSave())
            return false;

        string json = File.ReadAllText(SavePath);
        PendingLoadData = JsonUtility.FromJson<GameSaveData>(json);

        RoleManager.Instance.MaxHp = PendingLoadData.maxHp;
        RoleManager.Instance.CurHp = PendingLoadData.curHp;
        RoleManager.Instance.cardList = new List<string>(PendingLoadData.cardList);

        return true;
    }

    public static GameSaveData TakePendingLoadData()
    {
        GameSaveData data = PendingLoadData;
        PendingLoadData = null;
        return data;
    }

    public static void ClearPendingLoad()
    {
        PendingLoadData = null;
    }
}
