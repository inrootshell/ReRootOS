public enum EntityType  //实体类型枚举
{
    PlayerEntityType,   //玩家实体类型

    EnemyEntityType,    //敌人实体类型
    
    BossEntityType,     //boss实体类型

    NPCEntityType       //NPC实体类型
}

public struct EntityData   //实体数据结构
{
    public int currentHitPoints;        //当前血量

    public int maxHitPoints;            //当前最大血量

    public int attackPower;             //攻击力

    public float moveSpeed;             //移速

    public float invincibilityDuration; //受击无敌时间

    public float shootInterval;         //射击间隔

    public EntityType entityType;       //实体类型

    public EntityData(int currentHp, int maxHp, int atkPower, float speed , float shootInterval, float invincibleTime , EntityType entityType)
    {
        this.currentHitPoints = currentHp;
        this.maxHitPoints = maxHp;
        this.attackPower = atkPower;
        this.moveSpeed = speed;
        this.shootInterval = shootInterval;
        this.invincibilityDuration = invincibleTime;
        this.entityType = entityType;
    }
}
