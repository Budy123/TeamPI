using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : Character
{

    [Header("UI Option")]
    [SerializeField] public StatusUI _statusUI;
    [SerializeField] public Vector3 _uiPos;
    public Sprite _rangeSprite;

    // state
    private EnemyAttackState _attackState = new EnemyAttackState();
    private EnemyReadyState _readyState = new EnemyReadyState();
    private EnemyTraceState _traceState = new EnemyTraceState();
    private EnemyState _currentState = null;

    // Status
    enum AttackType { SINGLE, RANGE };

    [Header("Status(Enemy Only)")]
    [Tooltip("Original Damage를 기준으로 +- 몇만큼 범위로 삼을지 결정하는 변수")]
    [SerializeField] private float _damageRange = 10f;
    [SerializeField] private int _distance = 1;
    public int _Distance {  get { return _distance; } set { _distance = value; } }
    [SerializeField] private int _moveCount = 1;
    public int _MoveCount { get { return _moveCount; } }
    [SerializeField] private int _attackRange = 1;
    public int _AttackRange { get { return _attackRange; } }
    [SerializeField] private AttackType _attackType = AttackType.SINGLE;

    public PlayerCharacter _curTarget = null;

    public void ChangeState(EnemyState nextState, Enemy enemy)
	{
        _currentState.EndState(enemy);
        _currentState = nextState;
        _currentState.BeginState(enemy);
	}

    protected override void Start()
    {
        base.Start();
        this.RegistTargetForMoving(_CurTile);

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


    public bool _isTargetInDistance()
    {
        PlayerCharacter obj = null;
        obj = PathFinder._Instance.WhichInDistance(this.transform.position, _distance);
        _curTarget = obj;

        if (obj!=null)
        {
            return true;
        }
        else
            return false;
    }
}