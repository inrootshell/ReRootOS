using UnityEngine;
using UnityEngine.UI;
public class UIController : MonoBehaviour
{
    [SerializeField] Button startGameButton;    //开始游戏

    [SerializeField] Button exitGameButton;     //退出游戏

    [SerializeField] Button settingsButton;     //设置按钮

    [SerializeField] Button developer;          //开发人员

    string mainGameSceneName = "GameMainScene";
    private void Awake()
    {
        startGameButton.onClick.AddListener(() => 
        {
            LevelManager.Instance.LoadGameLevel(mainGameSceneName);
        });
    }
}
