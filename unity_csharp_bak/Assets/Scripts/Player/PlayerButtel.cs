using UnityEngine;

public class PlayerButtel : ButtelBase
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if(null == collision)
        {
            return;
        }
        Debug.Log(collision.gameObject.name);
        if(collision.gameObject.layer == GameTools.EnemyLayer)      //如果是敌人
        {
            collision.gameObject.GetComponent<EnemyEntityBase>().TakeDamage(harm);  //调用伤害对敌人造成伤害
            gameObject.SetActive(false);
        }
    }
}
