using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//游戏入口脚本
public class GameAPP : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //初始化配置表
        GameConfigManager.Instance.Init();


        //初始化声音管理器
        AudioManager.Instance.Init();

        //初始化用户信息
        RoleManager.Instance.Init();

        //显示loginUI 创建的名字要和resources中预制体的名字一致
        UIManager.Instance.ShowUI<LoginUI>("LoginUI");

        //播放背景音乐
        AudioManager.Instance.PlayBGM("bgm1");

        //初始化卡牌库
        CardLibraryManager.Instance.Init();

        //test
        string name = GameConfigManager.Instance.GetCardById("1001")["Name"];
        print(name);
    }
}
