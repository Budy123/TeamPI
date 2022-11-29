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
        base.Start();
        this.RegistTargetForMoving(_CurTile);
        _Distance = 2;

        _currentState = _readyState;
        _traceState.VisualizeAttackRange();
    }

    protected override void Update()
    {
        base.Update();
        _currentState.EnemyUpdate(this);

        _statusUI.UpdateEnemyUI(this);
        _statusUI.transform.position = Camera.main.WorldToScreenPoint(transform.position + _uiPos);
    }
}
