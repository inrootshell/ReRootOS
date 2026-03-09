using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    private static ResourceManager instance;

    private const string prefabPath = "Prefabs/";

    private Dictionary<string, GameObject> resourceDict = new Dictionary<string, GameObject>();
    public static ResourceManager Instance { get { return instance; } }

    public Dictionary<string, GameObject> ResourceDict { get { return resourceDict; } }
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

    public GameObject LoadResource(string name)
    {
        if(false == resourceDict.ContainsKey(name)) //key不存在则加载指定的值
        {
            GameObject resource = Resources.Load<GameObject>(prefabPath + name);

            if(null == resource)
            {
                Debug.LogError("Failed to load game resources!");
                return null;
            }
            resourceDict.Add(name, resource);       //加载完后将其添加至字典中
        }
        return resourceDict[name];                  //返回对应的游戏资源对象
    }
}