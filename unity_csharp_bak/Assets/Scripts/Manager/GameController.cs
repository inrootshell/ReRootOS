using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour     //游戏控制类 主要负责游戏逻辑判断敌人的生成等
{
    private static GameController instance;

    private bool isInstantiatePlayer = false;

    private bool isDeathPlayer = false;         //如果玩家死亡

    private GameObject player;
    public static GameController Instance
    {
        get
        {
            return instance;
        }
    }

    private void Awake()
    {
        if(null == instance)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }

        GameTools.ReadEntityData();     //初始化
        //开始游戏后
        //加载玩家
        //随机加载敌人
        //记录分数
        //检测玩家是否存活
        //玩家死亡跳转至死亡界面
        //玩家选择重玩或退出
    }

    private void Update()
    {
        //未实例化玩家并且当前场景为主游戏场景
        if(false == isInstantiatePlayer && SceneManager.GetActiveScene().name == GameTools.gameMainSceneName)
        {
            
            InitialPlayer();                //实例化玩家
            isInstantiatePlayer = true;     //将初始化玩家设为true
            StartCoroutine(RandmolyGenerateEnemy());
        }
    }

    private void InitialPlayer()    //初始化玩家
    {
        //实例化玩家
        //设置玩家位置
    }

    private void PlayerDeath()      //玩家死亡
    {
        if(isDeathPlayer)
        {
            Debug.Log("Player Death");
            //跳转到GameOver场景
            //LevelManager.ToGameOver();
        }
    }

    private void CheckPlayerDeath()
    {
        if(false == player.activeSelf)
        {
            isDeathPlayer = true;
        }
    }

    private IEnumerator RandmolyGenerateEnemy() //随机生成敌人
    {
        while(true)
        {
            //Debug.Log("Generate enemy"); //实例化敌人
            //随即设置敌人位置
            yield return GameTools.GenEnemyWaitTime;
        }
    }
}
