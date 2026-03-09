using System;
using System.IO;
using UnityEngine;
using System.Collections.Generic;
public static class GameTools
{
    private static int playerLayer = 6;    //玩家层

    private static int enemyLayer = 7;     //敌人层

    public const string entityTableName = "EntityDataTable.csv";    //实体表名

    public const string gameMainSceneName = "GameMainScene";        //游戏主场景名

    public const string startMenuSceneName = "StartMenuScene";      //游戏开始菜单

    private static float generateEnemyIntervalTime = 3f;            //生成敌人间隔时间

    private static Dictionary<int, EntityData> entityDataDict = new Dictionary<int, EntityData>();  //实体数据字典

    private static Dictionary<string, int> entityIdDict = new Dictionary<string, int>();            //实体名字与id的对应字典

    private static WaitForSeconds genEnemyWaitTime = new WaitForSeconds(generateEnemyIntervalTime);

    public static int PlayerLayer { get { return playerLayer; } }

    public static int EnemyLayer { get { return enemyLayer; } }

    public static float GenerateEnemyIntervalTime { get { return generateEnemyIntervalTime; } }

    public static WaitForSeconds GenEnemyWaitTime { get { return genEnemyWaitTime; } }

    //private static Dictionary<string, string[]> languageDict;
    public static Dictionary<int, EntityData> EntityDataDict
    {
        get
        {
            return entityDataDict;
        }
    }

    public static Dictionary<string, int> EntityIdDict
    {
        get
        {
            return entityIdDict;
        }
    }

    public static void ReadEntityData()                 //读取实体表格中的数据
    {
        if(0 == entityDataDict.Count)                   //如果没有加载表数据
        {
            if(false == File.Exists(Application.streamingAssetsPath + '/' + entityTableName))
            {
                Debug.Log(Application.streamingAssetsPath + '/' + entityTableName);
                Debug.LogError("Failed to read the file");
                return;
            }
            string[] entityTableData = File.ReadAllLines(Application.streamingAssetsPath + '/' + entityTableName);

            for(int index = 1;index < entityTableData.Length;index++)   //跳过表头
            {
                string[] data = entityTableData[index].Split(',');      //分割数据

                int entityId = Convert.ToInt32(data[0]);                //获取Id
                entityDataDict.Add(entityId, StringToEntityData(data));
                entityIdDict.Add(data[1], entityId);
            }
        }
    }

    public static EntityData GetTableEntityData(int id) //通过id获取实体数据
    {
        if(false == entityDataDict.ContainsKey(id))     //如果key不存在
        {
            Debug.LogError("The specified ID was not found!");
            return new EntityData();                    //返回一个默认结构
        }
        return entityDataDict[id];
    }

    public static EntityData StringToEntityData(string[] entityData)    //将表字符串数据转换为实例对象
    {
        EntityData data = new EntityData();
        
        data.maxHitPoints = Convert.ToInt32(entityData[2]);             //初始化最大血量
        data.attackPower = Convert.ToInt32(entityData[3]);              //初始化攻击力
        data.moveSpeed = Convert.ToSingle(entityData[4]);               //初始化移动速度
        data.shootInterval = Convert.ToSingle(entityData[5]);           //初始化射击间隔
        data.invincibilityDuration = Convert.ToSingle(entityData[6]);   //初始化受击无敌时间
        data.entityType = (EntityType)Enum.Parse(typeof(EntityType), entityData[7]);    //初始化实体类型

        return data;
    }

    public static int GetEntityId(string name)     //通过名字获取id
    {
        if (false == entityIdDict.ContainsKey(name))
        {
            Debug.LogError("The specified name was not found!");
            return -1;
        }
        return entityIdDict[name];
    }

    public static LayerMask LayerToLayerMask(int layer)
    {
        return 1 << layer;
    }
}