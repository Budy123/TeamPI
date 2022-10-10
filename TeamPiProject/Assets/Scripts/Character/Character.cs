using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("HP option")]

    [SerializeField] private float _maxHp = 70f;
    public float _MaxHp => _maxHp;

    [SerializeField] private float _currentHp = 70f;
    public float _CurrentHp { get { return _currentHp; } set { _currentHp = Mathf.Clamp(value, 0, _maxHp); } }

    [Header("Damage option")]
    [SerializeField] public float _originDamage = 20f;
    [SerializeField] public float _buffValue = 0f;
    [SerializeField] public int _round = 1;

/*    [Header("Buff option")]
    public List<BuffInfo> _buffList = new List<BuffInfo>();*/

    // 이동 관련
    [Header("Moving option")]
    [Tooltip("캐릭터가 목표 좌표에서 +Y 방향으로 얼마만큼 이동할지 결정합니다"), SerializeField]
    private float _yCorrectionValue; // y 값 보정치
    [Tooltip("캐릭터가 목표와 얼마만큼 가까워졌을 때 이동을 멈출지 결정합니다"), SerializeField]
    private float _distanceForEndMove;
    [SerializeField] private float _moveSpeed = 10f;
    private bool _isMoving;
    private Vector2 _targetPos;
    private Tile _curTile;

    [Header("Test Only")]
    public bool testTrigger;
    public GameObject testTarget;

    protected virtual void Start()
    {
        _isMoving = false;
        testTrigger = false;
        _currentHp = _maxHp;
    }

    protected virtual void Update()
    {
        // 캐릭터 이동
        if (_isMoving) // 캐릭터가 움직이는 상태라면
        {
            float dis = Vector3.Distance(_targetPos, transform.position);
            if (dis < _distanceForEndMove) // 타겟과의 거리가 설정한 값 미만이라면
            {
                _isMoving = false;
                transform.position = _targetPos; // 오차 제거
            }
            else
            {
                // 이동속도에 맞춰선형 보간으로 이동
                transform.position = Vector2.Lerp(transform.position, _targetPos, Time.deltaTime * _moveSpeed);
            }
        }

        // test
        if (testTrigger)
        {
            //RegistTargetForMoving(testTarget);
            testTrigger = false;
        }
    }

    public void RegistTargetForMoving(Tile target)
    {
        if (_curTile != null)
        {
            _curTile._ObjectOnTile = null;
        }
        
        _targetPos = (Vector2)target.transform.position + (Vector2.up * _yCorrectionValue);
        target._ObjectOnTile = gameObject;
        _curTile = target;
        _isMoving = true;
    }

    public void ExchangePosition(GameObject target, bool targetIsCharacter)
    {
        Vector3 pos = transform.position;
        transform.position = target.transform.position;

        if (targetIsCharacter)
        {
            target.transform.position = pos;
        }
    }
}
