using UnityEngine;

public class PlayerAttackRangeCheck : MonoBehaviour
{
    PlayerController playerController;
    private void Awake()
    {
        playerController = transform.parent.GetComponent<PlayerController>();
        if(null == playerController)
        {
            Debug.LogError("PlayerController component not found!");
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(null != playerController && collision.gameObject.layer == GameTools.EnemyLayer)
        {
            playerController.enableAttack = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (null != playerController && collision.gameObject.layer == GameTools.EnemyLayer)
        {
            playerController.enableAttack = false;
        }
    }
}
