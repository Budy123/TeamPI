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
			bool _isTarget = _enemy._isTargetInDistance();

			if (_enemy._CurrentHp <= 0)
				_enemy.ChangeState(new EnemyDeadState(), _enemy);

			else if (_isTarget)
				_enemy.ChangeState(_enemy._attackState, _enemy);
			else if (!_isTarget)
				_enemy.ChangeState(_enemy._traceState, _enemy);

		}
	}
}
