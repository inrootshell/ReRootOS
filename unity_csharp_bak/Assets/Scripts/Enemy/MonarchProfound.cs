using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonarchProfound : EnemyEntityBase      //Ô¨Ä¬¾ýÍõ Boss
{
    private const string enemyName = "MonarchProfound";
    protected override void Start()
    {
        entityData = GameTools.GetTableEntityData(GameTools.GetEntityId(enemyName));
        entityData.currentHitPoints = entityData.maxHitPoints;
    }

    public override void Death()
    {
        
    }
}
