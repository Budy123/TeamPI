using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spirit_ReadyState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
		_enemy._curTarget = null;
	}

	public override void EndState(Enemy _enemy)
	{

	}

	public override void EnemyUpdate(Enemy _enemy)
	{
		if (TurnManager._Instance._curTurn == Condition.ENEMY_TURN)
		{
			for (int i = 0; i < EnemyManager._Instance._curEnemyList.Count; i++)
			{

				bool _isTarget = EnemyManager._Instance._curEnemyList[i]._isTargetInDistance();

				if (EnemyManager._Instance._curEnemyList[i]._CurrentHp <= 0)
					EnemyManager._Instance._curEnemyList[i].ChangeState(new EnemyDeadState(), EnemyManager._Instance._curEnemyList[i]);

				else if (_isTarget)
					EnemyManager._Instance._curEnemyList[i].ChangeState(new Enemy_Spirit_AttackState(), EnemyManager._Instance._curEnemyList[i]);
				else if (!_isTarget)
					EnemyManager._Instance._curEnemyList[i].ChangeState(new Enemy_Spirit_TraceState(), EnemyManager._Instance._curEnemyList[i]);
			}

		}
	}
}
