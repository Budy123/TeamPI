using FMODUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;


[RequireComponent(typeof(BoxCollider2D))]
public class Character : MonoBehaviour
{
    public List<int> test = new List<int>();

    [Header("HP option")]

    [SerializeField] private float _maxHp = 70f;
    public float _MaxHp => _maxHp;

    [SerializeField] private float _currentHp = 70f;
    public float _CurrentHp { get { return _currentHp; } set { _currentHp = Mathf.Clamp(value, 0, _maxHp); } }
    public bool _isLive; // 생존 여부

    [Header("Damage option")]
    [SerializeField] private float _currentDamage = 20f;
    [SerializeField] private float _originDamage = 20f;
    [SerializeField] private float _maxDamage = 100f;

    public float _CurrentDamage { get { return _currentDamage; } set { _currentDamage = Mathf.Clamp(value, 0, _maxDamage); } }
    public float _OriginDamage { get { return _originDamage; } }

    //[SerializeField] public List<Condition> _conditions;

    [Header("Condition option")]
    public List<BuffInfo> _getBuffList = new List<BuffInfo>();
    public bool _isGetWeakness = false; //약점
    //public bool _isGetWeak = false;     //약화
    public bool _isGetStunned = false;  //기절
    //public bool _isGetStronger = false; //강화
    public bool _isGetImmortality = false; //불사
    public bool _isGetInvincibility = false; //무적
    //public bool _isGetDefense = false; //방어
    public bool _isHitted = false;

    // 이동 관련
    [Header("Moving option")]
    [Tooltip("캐릭터가 목표 좌표에서 +Y 방향으로 얼마만큼 이동할지 결정합니다"), SerializeField]
    private float _yCorrectionValue; // y 값 보정치
    [Tooltip("캐릭터가 목표와 얼마만큼 가까워졌을 때 이동을 멈출지 결정합니다"), SerializeField]
    private float _distanceForEndMove;
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] public bool _isMoving;
    private GameObject _target;
    [SerializeField]private Tile _curTile;
    public Tile _CurTile { get { return _curTile; } set { _curTile = value; } }
    private StudioEventEmitter _moveEmitter;

    // 개체 정보
    [Header("Character Status")]
    [SerializeField] private string _name;
    public Animator _animator;

    [Header("Test Only")]
    public bool _testTrigger;
    public GameObject _testTarget;

	private void Awake()
	{
		_isMoving = false;
		_animator = GetComponent<Animator>();
        _moveEmitter = gameObject.AddComponent<StudioEventEmitter>();
        _moveEmitter.EventReference = PlayerManager._Instance._soundEvents.GetSoundEventData("CharMove")._soundEvent;
	}

	protected virtual void Start()
    {
        _testTrigger = false;
        _isLive = true;
        //_currentHp = _maxHp;
    }

    protected virtual void Update()
    {
        // 캐릭터 이동
        if (_isMoving) // 캐릭터가 움직이는 상태라면
        {
            float dis = Vector3.Distance(_target.transform.position, transform.position);
            if (dis < _distanceForEndMove) // 타겟과의 거리가 설정한 값 미만이라면
            {
                _isMoving = false;
                transform.position = _target.transform.position; // 오차 제거
            }
            else
            {
                // 이동속도에 맞춰선형 보간으로 이동
                transform.position = Vector2.Lerp(transform.position, _target.transform.position, Time.deltaTime * _moveSpeed);
            }
        }

        // test
        if (_testTrigger)
        {
            //RegistTargetForMoving(testTarget);
            _testTrigger = false;
        }

        BuffManager._Instance.DeActiveBuff(this);
        if (_isGetImmortality)
            if(_currentHp <= 1)
                _currentHp = 1;
    }

    public void RegistTargetForMoving(Tile target)
    {
        if (_curTile != null)
        {
            _curTile._ObjectOnTile = null;
        }

        if (_isGetStunned) //기절 검사
            return;
        else
        {
            //_targetPos = (Vector2)target.transform.position + (Vector2.up * _yCorrectionValue);
            _target = target.gameObject;
            target._ObjectOnTile = gameObject;
            _curTile = target;
            _isMoving = true;
            _moveEmitter.Play();
		}
    }

    public void ExchangePosition(GameObject target, bool targetIsCharacter)
    {
        Vector3 pos = transform.position;
        transform.position = target.transform.position;

        if (target.tag == "Tile")
        {
            if(_curTile != null)
                _curTile._ObjectOnTile = null;
            _curTile = target.GetComponent<Tile>();
            _curTile._ObjectOnTile = gameObject;
        }
            
        if (targetIsCharacter)
        {
            // 타일 교체
            Character t = target.GetComponent<Character>();
            Tile curTile = _curTile;
            _curTile = t._curTile;
            t._curTile = curTile;

            // 타겟 위치 교체
            target.transform.position = pos;

            // 타일 위의 오브젝트 교체
            _curTile._ObjectOnTile = gameObject;
            t._curTile._ObjectOnTile = target;
        }
    }

    public virtual float HitCharacter(Character attacker, float damage)
    {
        Debug.Log("공격 계산");

        float finalDamage = damage;

		
		DamagedCharacter(finalDamage);

        return finalDamage;
    }

    public virtual float AttackCharacter(Character defenser, float damage)
    {
        if(_isGetWeakness)
            damage += damage / 2;
        if (_isGetInvincibility)
            damage = 0;

        _animator.SetTrigger("Attack");

        return defenser.HitCharacter(this, damage);
    }

    public virtual void DamagedCharacter(float damage)
    {
		_currentHp -= damage;

        if (_currentHp <= 0)
            DeathProc();
	}

    // 본 메소드는 attacker가 한 칸 범위에 있을 때를 상정하고 제작함
    public void KnockBack(Transform attacker, int count)
    {
        Vector2 dir = ((Vector2)transform.position - (Vector2)attacker.position).normalized;

        // 타일 계산
        
        Tile tile = null;
        for(int i = count; i > 0; i--)
        {
            int horizontal = dir.y == 0 ? 2 : 1;

            Collider2D[] objs = Physics2D.OverlapCircleAll((Vector2)transform.position + dir * count * horizontal, 0.05f); // 해당 위치 타일 검사
            for (int objIndex = 0; objIndex < objs.Length; objIndex++)
            {
                if (objs[objIndex].gameObject.layer == LayerMask.NameToLayer("Interactable") && objs[objIndex].gameObject.CompareTag("Tile")) // 타일이 있는가
                {
                    tile = objs[objIndex].gameObject.GetComponent<Tile>();
                    break;
                }
            }

            if (tile != null)
                break;
        }
        
        if(tile != null)
        {
            RegistTargetForMoving(tile);
        }
    }

    public virtual void DeathProc()
    {
        _animator.SetBool("Died", true);
        _isLive = false;
		gameObject.SetActive(false);
	}

    public virtual void ReviveProc(int revivalHP, bool isFullHP = false)
    {
		_isLive = true;
		gameObject.SetActive(true);
		_animator.SetBool("Died", false);

		if (isFullHP)
            _currentHp = _maxHp;
        else
            _currentHp = revivalHP;
	}

    public void SetTile(Tile tile)
    {
        _curTile = tile;
        tile._ObjectOnTile = gameObject;
    }
}
