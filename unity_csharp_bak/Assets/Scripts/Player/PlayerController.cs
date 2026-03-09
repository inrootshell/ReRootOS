using System.Collections;
using UnityEngine;
using UnityEngine.Events;
public class PlayerController : MonoBehaviour        //玩家控制器
{
    private static PlayerController playerInstance;  //玩家实例

    public EntityData playerData;

    private float verticalInput;

    private float horizontalInput;

    private const string horizontal = "Horizontal";

    private const string vertical = "Vertical";

    private GameObject attackRange;     //攻击范围

    public bool enableAttack;           //启用攻击

    private GameObject buttel;
    public static PlayerController PlayerInstance 
    { 
        get 
        {
            return playerInstance;
        }
    }
    private void Awake()
    {
        if(null == playerInstance)
        {
            //读取表格数据
            playerInstance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            Destroy(this);
        }
    }

    private void Start()
    {
        StartCoroutine(Attack());
        playerData = GameTools.GetTableEntityData(GameTools.GetEntityId(name));
        buttel = ResourceManager.Instance.LoadResource("PlayerButtel");     //加载子弹
        if (null == buttel)
        {
            Debug.LogError("Loading resource error!");
        }
    }

    private void Update()
    {
        CheckInput();
        
        Movement();
    }
    private void Movement()
    {
        transform.Translate(Vector3.up * verticalInput * playerData.moveSpeed * Time.deltaTime);
        transform.Translate(Vector3.right * horizontalInput * playerData.moveSpeed * Time.deltaTime);
    }

    private IEnumerator Attack()
    {
        while(true)             //每帧检测
        {
            if(enableAttack)    //如果进入攻击范围
            { 
                GenerateButtel();
                yield return new WaitForSeconds(playerData.shootInterval);
            }
            yield return null;
        }
    }

    private void GenerateButtel()
    {
        GameObject buttelObject = Instantiate<GameObject>(buttel);
        if (null == buttelObject)
        {
            Debug.LogError("buttelObject is null");
        }
        buttelObject.GetComponent<ButtelBase>().harm = playerData.attackPower;
        Vector3 buttelPosition = transform.position;
        buttelPosition.y += 1;
        buttel.transform.position = buttelPosition;
    }
    private void CheckInput()
    {
        horizontalInput = Input.GetAxisRaw(horizontal);
        verticalInput = Input.GetAxisRaw(vertical);
    }
    public void TakeDamage(float harm)
    {
        //受伤后失去血量
        playerData.currentHitPoints = Mathf.Min(0, playerData.currentHitPoints - (int)harm);
    }

    private void Death(UnityAction deathEvent)
    {
        //生成爆炸特效
        deathEvent?.Invoke();
        gameObject.SetActive(false);    //将玩家设置为非激活
    }
}

