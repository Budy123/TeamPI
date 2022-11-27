using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{

	}

	public override void EndState(Enemy _enemy)
	{
	}

	public override void EnemyUpdate(Enemy _enemy)
	{
		if(TurnManager._Instance._curTurn == Condition.ENEMY_TURN)
        {
			EnemyAttack(_enemy);
			_enemy.ChangeState(new EnemyReadyState());
			TurnManager._Instance.SetPlayerTurn();
		}
	}

	public virtual void EnemyAttack(Enemy _enemy)
    {
        _enemy.AttackCharacter(_enemy._curTarget, _enemy._CurrentDamage);
		Debug.Log("AttackPlayer");
	}
}
