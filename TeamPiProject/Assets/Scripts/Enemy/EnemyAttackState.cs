using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
		EnemyAttack(_enemy);
		_enemy.ChangeState(new EnemyReadyState(), _enemy);
		TurnManager._Instance.SetPlayerTurn();
	}

	public override void EndState(Enemy _enemy)
	{
	}

	public override void EnemyUpdate(Enemy _enemy)
	{
		if(TurnManager._Instance._curTurn == Condition.ENEMY_TURN)
        {

		}
	}

	public virtual void EnemyAttack(Enemy _enemy)
    {
        _enemy.AttackCharacter(_enemy._curTarget, _enemy._CurrentDamage);
		_enemy._curTarget._isHitted = true;
		Debug.Log("AttackPlayer");
	}
}
