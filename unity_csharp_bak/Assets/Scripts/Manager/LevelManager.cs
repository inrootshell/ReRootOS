using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;

    public static LevelManager Instance 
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
    }

    public void LoadGameLevel(string levelName) //加载关卡
    {
        SceneManager.LoadScene(levelName);      //加载指定场景
    }
}

