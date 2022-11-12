using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 일반 FSM의 IDLE역할
// 턴 끝 ~ 턴 시작까지의 동작(예 : 공격 범위 표시)
public class EnemyReadyState : EnemyState
{
	public override void BeginState(Enemy _enemy)
	{
	}

	public override void EndState(Enemy _enemy)
	{
	}

	public override void EnemyUpdate(Enemy _enemy)
	{
	}

	public virtual void VisualizeAttackRange(Enemy _enemy)
	{

	}
}
