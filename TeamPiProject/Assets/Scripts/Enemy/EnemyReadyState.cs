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
					EnemyManager._Instance._curEnemyList[i].ChangeState(new EnemyAttackState(), EnemyManager._Instance._curEnemyList[i]);
				else if (!_isTarget)
					EnemyManager._Instance._curEnemyList[i].ChangeState(new EnemyTraceState(), EnemyManager._Instance._curEnemyList[i]);
			}

		}
	}
}
