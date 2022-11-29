using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 일반 FSM의 IDLE역할
// 턴 끝 ~ 턴 시작까지의 동작(예 : 공격 범위 표시)
public class EnemyReadyState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
		_enemy._curTarget = null;
		VisualizeAttackRange(_enemy);
	}

	public override void EndState(Enemy _enemy)
	{
		PathFinder._Instance.ClearFixedNodes();
	}

	public override void EnemyUpdate(Enemy _enemy)
	{
		if (TurnManager._Instance._curTurn == Condition.ENEMY_TURN)
		{
			PathFinder._Instance.DrawTileDeafult();
			bool _isTarget = _enemy._isTargetInDistance();

			if (_enemy._CurrentHp <= 0)
				_enemy.ChangeState(new EnemyDeadState());

			else if (_isTarget)
				_enemy.ChangeState(new EnemyAttackState());
			else if (!_isTarget)
				_enemy.ChangeState(new EnemyTraceState());

		}
	}

	public virtual void VisualizeAttackRange(Enemy _enemy)
	{
		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(_enemy.transform.position, PathFinder._Instance._maxRoadLenght);
		PathFinder._Instance.DrawRange(nodes, _enemy._rangeSprite, _enemy._Distance, true, true);

		Debug.Log("VisualizeAttackRange");
	}
}
