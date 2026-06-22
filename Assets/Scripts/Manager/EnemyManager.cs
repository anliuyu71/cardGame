using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敌人管理器
/// </summary>
public class EnemyManager 
{
    public static EnemyManager Instance = new EnemyManager();

    private List<Enemy> enemyList;//存储战斗中的敌人

    /// <summary>
    /// 加载敌人资源
    /// </summary>
    /// <param name="id"></param>
    public void LoadRes(string id)
    {
        enemyList = new List<Enemy>();

        //Id	Name	EnemyIds	Pos	
        //10003   3   10001 = 10002 = 10003   3,0,1 = 0,0,1 = -3,0,1
        //读取关卡表
        Dictionary<string,string>levelData = GameConfigManager.Instance.GetLevelById(id);

        //敌人id信息
        string[] enemyIds = levelData["EnemyIds"].Split('=');

        //敌人位置信息
        string[] enemyPos = levelData["Pos"].Split('=');

        for (int i = 0;i<enemyIds.Length;i++)
        {
            string enemyId = enemyIds[i];

            string[] posArr = enemyPos[i].Split(',');
            //敌人位置
            float x = float.Parse(posArr[0]);
            float y = float.Parse(posArr[1]);
            float z = float.Parse(posArr[2]);

            //根据id获取单个敌人信息
            Dictionary<string,string>enemyData = GameConfigManager.Instance.GetEnemyById(enemyId);
            
            GameObject obj = Object.Instantiate(Resources.Load(enemyData["Model"])) as GameObject;//从资源路径加载对应的敌人模型

            Enemy enemy = obj.AddComponent<Enemy>();//添加敌人脚本组件
            enemy.Init(enemyData);//储存敌人信息

            //储存到敌人列表中
            enemyList.Add(enemy);

            obj.transform.position = new Vector3(x, y, z);
        }
    }

    //移除敌人
    public void DeleteEnemy(Enemy enemy)
    {
        enemyList.Remove(enemy);


        //后续做是否击杀所有怪物的判断
        if(enemyList.Count == 0)
        {
            FightManager.Instance.ChangeType(FightType.Win);
        }
    }

    //执行活着的怪物行为
    public IEnumerator DoAllEnemyAction()
    {
        for (int i = 0; i < enemyList.Count; i++)
        {
            yield return FightManager.Instance.StartCoroutine(enemyList[i].DoAction());
        }

        //行动完成后 更新所有敌人行为
        for (int i = 0; i < enemyList.Count; i++)
        {
            enemyList[i].SetRandomAction();
        }
        FightManager.Instance.ChangeType(FightType.Player);
    }
}
