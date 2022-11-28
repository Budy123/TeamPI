using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

/*[SerializeField]
public abstract class Condition
{
    public enum ConditionType
    {
        Attack, Defense, PreTurn
    }

    public int _round = 1;
    public ConditionType _type;
    public abstract void ProcCondition();
}

public class TurnCondition : Condition
{
    TurnCondition() { _type = ConditionType.PreTurn; }

    public override void ProcCondition()
    {
        throw new NotImplementedException();
    }
}

public class BattleCondition : Condition
{
    public float _buffValue = 0f;

    BattleCondition() { _type = ConditionType.Attack; }
    public override void ProcCondition()
    {
        throw new NotImplementedException();
    }
}*/

[RequireComponent(typeof(BoxCollider2D))]
public class Character : MonoBehaviour
{

    [Header("HP option")]

    [SerializeField] private float _maxHp = 70f;
    public float _MaxHp => _maxHp;

    [SerializeField] private float _currentHp = 70f;
    public float _CurrentHp { get { return _currentHp; } set { _currentHp = Mathf.Clamp(value, 0, _maxHp); } }

    [Header("Damage option")]
    [SerializeField] private float _currentDamage = 20f;
    [SerializeField] private float _originDamage = 20f;
    [SerializeField] private float _maxDamage = 100f;

    public float _CurrentDamage { get { return _currentDamage; } set { _currentDamage = Mathf.Clamp(value, 0, _maxDamage); } }
    //[SerializeField] public List<Condition> _conditions;

    [Header("Condition option")]
    public List<BuffInfo> _buffList = new List<BuffInfo>();

    // 이동 관련
    [Header("Moving option")]
    [Tooltip("캐릭터가 목표 좌표에서 +Y 방향으로 얼마만큼 이동할지 결정합니다"), SerializeField]
    private float _yCorrectionValue; // y 값 보정치
    [Tooltip("캐릭터가 목표와 얼마만큼 가까워졌을 때 이동을 멈출지 결정합니다"), SerializeField]
    private float _distanceForEndMove;
    [SerializeField] private float _moveSpeed = 10f;
    private bool _isMoving;
    private GameObject _target;
    private Tile _curTile;

    // 개체 정보
    [Header("Character Status")]
    [SerializeField] private string _name;

    [Header("Test Only")]
    public bool testTrigger;
    public GameObject testTarget;

    protected virtual void Start()
    {
        _isMoving = false;
        testTrigger = false;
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
        if (testTrigger)
        {
            //RegistTargetForMoving(testTarget);
            testTrigger = false;
        }
    }

    private void Awake()
    {
        
    }

    public void RegistTargetForMoving(Tile target)
    {
        if (_curTile != null)
        {
            _curTile._ObjectOnTile = null;
        }

        //_targetPos = (Vector2)target.transform.position + (Vector2.up * _yCorrectionValue);
        _target = target.gameObject;
        target._ObjectOnTile = gameObject;
        _curTile = target;
        _isMoving = true;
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

		// 피격 데미지 처리(피격 데미지 감소 등)
		DamagedCharacter(finalDamage);

        return finalDamage;
    }

    public virtual float AttackCharacter(Character defenser, float damage)
    {
        // 공격 데미지 처리(데미지 뻥튀기 버프 등)

        return defenser.HitCharacter(this, damage);
    }

    public virtual void DamagedCharacter(float damage)
    {
		_currentHp -= damage;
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

    public void CreateBuff(Character character, int type, int round, int icon)
    {
        GameObject obj = Instantiate(BuffPanel._Instance._buffPrefab, BuffPanel._Instance._buffPanel.position, Static.QI, transform);
        obj.GetComponent<RectTransform>().anchoredPosition = BuffPanel._Instance._buffPanel.anchoredPosition;
        obj.GetComponent<BuffInfo>().Init(character, type, round);
        obj.GetComponent<UnityEngine.UI.Image>().sprite = BuffPanel._Instance._buffIcons[icon];
    }

    public void SetTile(Tile tile)
    {
        _curTile = tile;
        tile._ObjectOnTile = gameObject;
    }
}
