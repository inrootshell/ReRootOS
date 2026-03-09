using UnityEngine;

public class EnemyAttackRangeCheck : MonoBehaviour
{
    EnemyEntityBase enemyEntity;

    private void Awake()
    {
        enemyEntity = transform.parent.gameObject.GetComponent<EnemyEntityBase>();
        if(null == enemyEntity)
        {
            Debug.LogError("EnemyEntity not found!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(null != enemyEntity && collision.gameObject.layer == GameTools.PlayerLayer)
        {
            enemyEntity.enableAttack = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (null != enemyEntity && collision.gameObject.layer == GameTools.PlayerLayer)
        {
            enemyEntity.enableAttack = false;
        }
    }
}
