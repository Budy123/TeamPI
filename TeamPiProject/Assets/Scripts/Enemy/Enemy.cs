using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : Character
{
    [Header("UI Option")]
    [SerializeField] public StatusUI _statusUI;
    [SerializeField] private Vector3 _uiPos;

    // state
    private EnemyAttackState _attackState = new EnemyAttackState();
    private EnemyReadyState _readyState = new EnemyReadyState();
    private EnemyTraceState _traceState = new EnemyTraceState();
    private EnemyState _currentState;

    // Status
    enum AttackType { SINGLE, RANGE};

    [Header("Status(Enemy Only)")]
    [Tooltip("Original Damage를 기준으로 +- 몇만큼 범위로 삼을지 결정하는 변수")]
    [SerializeField] private float _damageRange = 10f;
    [SerializeField] private int _distance = 1;
    [SerializeField] private int _moveCount = 1;
    [SerializeField] private int _attackRange = 1;
    [SerializeField] private AttackType _attackType = AttackType.SINGLE;

    public void ChangeState(EnemyState nextState)
	{
        _currentState.EndState(this);
        _currentState = nextState;
        _currentState.BeginState(this);
	}

	protected override void Start()
	{
		base.Start();
        _currentState = _readyState;
	}

	protected override void Update()
    {
        base.Update();
        _currentState.EnemyUpdate(this);
        _statusUI.UpdateEnemyUI(this);
        _statusUI.transform.position = transform.position + _uiPos;
    }
}