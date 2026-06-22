using UnityEngine;

public enum ModuleType
{
    Map
}

public class RandomUtility : MonoBehaviour
{
    public static RandomUtility Instance;

    private void Awake()
    {
        Instance = this;
    }

    public System.Random GetRandomGenerator(ModuleType type)
    {
        return new System.Random();
    }
}