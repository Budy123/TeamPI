using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Spirit : Enemy
{

    protected override void Start()
    {
        _attackState = new Enemy_Spirit_AttackState();
        _readyState = new Enemy_Spirit_ReadyState();
        _traceState = new Enemy_Spirit_TraceState();
        _Distance = 2;
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }
}
