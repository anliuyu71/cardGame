using UnityEngine;

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    private MapNode[,] map;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }


    public void SetMapData(MapNode[,] data)
    {
        map = data;
    }
}