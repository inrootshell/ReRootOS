using UnityEngine;

public class EnemyButtel : ButtelBase
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (null == collision)
        {
            return;
        }

        if (collision.gameObject.layer == GameTools.PlayerLayer)      //如果是玩家
        {
            collision.gameObject.GetComponent<PlayerController>().TakeDamage(harm);  //调用伤害对玩家造成伤害
        }
        gameObject.SetActive(false);
    }
}
