using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDeadState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
		EnemyManager._Instance.EnemyDead(_enemy);

	}

	public override void EndState(Enemy _enemy)
	{
		
	}

	public override void EnemyUpdate(Enemy _enemy)
	{

	}
}
