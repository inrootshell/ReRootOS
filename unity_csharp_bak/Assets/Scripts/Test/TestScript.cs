using UnityEngine;
public class TestScript : MonoBehaviour
{
    [Range(0, 100)]
    public int volumeValue;

    public GameObject enemy;
    private void Awake()
    {

        /*
         * BulletDamage
         * 触发碰撞
         * if(gameObject.tag == "Player")           //如果是玩家
         * {
         *      PlayerController pc = gameObject.GetComponent<PlayerController>(); //获取玩家控制器
         *      pc.TakeDamage(bullet.attackPower);       //调用受激
         * }
         * EnemyEntityBase eeb = gameObject.GetComponent<EnemyEntityBase>();        //获取敌人实体控制脚本
         * eeb.TakeDamage(bullet.attackPower);
         */
        //EnemyEntityBase eeb = enemy.GetComponent<EnemyEntityBase>();
        //eeb.TakeDamage(12);
        /*AudioManager.Instance.SetAudioVolume(volumeValue);  //设置声音 OK
        GameTools.ReadEntityData();
        GameTools.ReadEntityData();
        GameTools.ReadEntityData();
        EntityData entityData = GameTools.GetTableEntityData(0);
        GameTools.GetTableEntityData(12);
        Debug.Log("Rimefang id: " + GameTools.GetEntityId("Rimefang"));
        GameTools.GetEntityId("h");
        Debug.Log("maxHp: " + entityData.maxHitPoints);
        Debug.Log("attack: " + entityData.attackPower);
        Debug.Log("speed: " + entityData.moveSpeed);
        Debug.Log("type: " + entityData.entityType);
        Debug.Log("Shoot:" + entityData.shootInterval);
        Debug.Log("Damage:" + entityData.invincibilityDuration);
        Debug.Log("Type:" + entityData.entityType.ToString());
        Debug.Log("---------------------------------------"); ;
        foreach (var keyValues in GameTools.EntityIdDict)
        {
            Debug.Log("Key: " + keyValues.Key + " Value: " + keyValues.Value);
        }
        */
    }
}
