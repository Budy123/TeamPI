using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spirit : Enemy
{
    private Enemy_Spirit_AttackState _attackState = new Enemy_Spirit_AttackState();
    private Enemy_Spirit_ReadyState _readyState = new Enemy_Spirit_ReadyState();
    private Enemy_Spirit_TraceState _traceState = new Enemy_Spirit_TraceState();
    private EnemyState _currentState = null;

    protected override void Start()
    {
		_Distance = 2;
		base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }
}
