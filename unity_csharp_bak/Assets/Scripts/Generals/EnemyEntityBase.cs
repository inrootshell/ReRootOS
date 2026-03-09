using UnityEngine;

public abstract class EnemyEntityBase : MonoBehaviour   //敌人实体基类
{
    public EntityData entityData;

    public bool enableAttack;

    protected abstract void Start();
    protected virtual void Update()
    {
        Movement();

        Attack();

        Death();
    }
    public virtual void Movement()              //移动
    {
        transform.Translate(Vector2.up * entityData.moveSpeed * Time.deltaTime);  //向前移动
    }

    public virtual void Attack()                //攻击
    {
        if(enableAttack)
        {
            //Debug.Log("fire!!!");
        }
    }

    public virtual void TakeDamage(float harm)  //受伤
    {
        if(0 == entityData.currentHitPoints)
        {
            return;
        }
        entityData.currentHitPoints = (int)Mathf.Clamp(entityData.currentHitPoints - harm, 0, entityData.maxHitPoints);
        Debug.Log(entityData.currentHitPoints);
    }
    public virtual void Death()
    {
        if (0 == entityData.currentHitPoints)
        {
            gameObject.SetActive(false);
        }
    }
}
