using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : EnemyEntityBase   //Ëª×Ä ÆÕÍ¨µÐÈË
{
    private const string entityName = "Rimefang";
    protected override void Start()
    {
        entityData = GameTools.GetTableEntityData(GameTools.GetEntityId(entityName));
    }

    protected override void Update()
    {
        base.Update();
    }

    public override void Death()
    {
        
    }
}
