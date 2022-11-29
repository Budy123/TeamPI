using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCharacter : Character
{
	[Serializable]
	public class SpecialMoveIndicator
    {
        [Serializable]
        public struct UIData
        {
			private Image _uiImage;
            [SerializeField] private Sprite _uiSprite;

            public void SetImage(Image image) { _uiImage = image; }
            public void SetUI() { _uiImage.sprite = _uiSprite; }
		}

        [Serializable]
        public struct UISize
        {
            [SerializeField] private float _width;
            [SerializeField] private float _height;
            [SerializeField] private float _posX;
            [SerializeField] private float _posY;
            private RectTransform _ui;
            public RectTransform _uiRect { get { return _ui; } }

            public void SetUITransform(RectTransform rect) { _ui = rect; }
            public void SetUI() { _ui.sizeDelta = new Vector2(_width, _height); _ui.anchoredPosition = new Vector2(_posX, _posY); }
			public void SetPos(Vector2 pos) { _posX = pos.x; _posY = pos.y; }
        }

        [Range(0, 1)] public float _voidSpaceOpacity;
        [HideInInspector] public Image _voidSpaceImage;
        public UISize _ilustrationSize; 
        public UISize _emblemSize; 
        public UIData _ilustrationUI;
        public UIData _emblemUI;
        public UIData _lineUI;

        public void SetUI()
        {
            _ilustrationSize.SetUI();
            _emblemSize.SetUI();

            _ilustrationUI.SetUI();
            _emblemUI.SetUI();
            _lineUI.SetUI();

            Color c = _voidSpaceImage.color;
            c.a = _voidSpaceOpacity;
			_voidSpaceImage.color = c;
		}
    }


    [Header("Shield Option")]
    [SerializeField] private float _maxShield;
    public float _MaxShield => _maxShield;

    [SerializeField] private float _currentShield;
    public float _CurrentShield { get { return _currentShield; } set { _currentShield = Mathf.Clamp(value, 0, _MaxShield); } }

    [Header("UI Option")]
    public StatusUI _statusUI;
    private SpecialMoveData _smData;
    [SerializeField] private Sprite _facecut;
    public SpecialMoveIndicator _smIndicator;
	public string _smDescText;

	[Header("Passive Option")]
    [SerializeField] private bool _canShamanSave = true;

	[Header("State Option")]
	[SerializeField] Sprite _tombSprite;
	[SerializeField] MeshRenderer _spineRenderer;
	[SerializeField] SpriteRenderer _tombRenderer;

	[Header("Sound")]
	[SerializeField] SoundManager.SoundEventEmitters attackSound;

	[Header("ETC")]
	public int _casterID;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateUI(this);
        _statusUI.SetFace(_facecut);
        _smData = _statusUI.gameObject.GetComponent<SpecialMoveData>();
        _smData._casterID = _casterID; 
		_tombRenderer.enabled = false;
		_tombRenderer.sprite = _tombSprite;
		_spineRenderer.enabled = true;
	}

    protected override void Update() 
    {
        base.Update();
		/*if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
			ActivePassive(_casterID);*/

		if (_isHitted)
		{
			_animator.SetTrigger("Hit");
			_isHitted = false;
		}
	}

    public override float HitCharacter(Character attacker, float damage)
    {
        Debug.Log("공격 계산");

        float finalDamage = damage;

        // 피격 데미지 처리(피격 데미지 감소 등)

        float remainDamage = finalDamage;
        if (_CurrentShield > 0 && damage > 0)
        {
            remainDamage -= _CurrentShield; // 잔여 데미지 계산
            _CurrentShield -= finalDamage; // 쉴드 차감
            if (remainDamage < 0) // 잔여 데미지가 음수라면
                remainDamage = 0; // 잔여 데미지를 0으로
        }

        _CurrentHp -= remainDamage; // 실제 체력 차감
		if (_CurrentHp <= 0) DeathProc();
		_statusUI.UpdateUI(this);

		return finalDamage;
    }

	public override float AttackCharacter(Character defenser, float damage)
	{
		int rand = UnityEngine.Random.Range(0, 3);
		attackSound._eventEmitters[rand].Play();
		return base.AttackCharacter(defenser, damage);
	}

	public void AddSheild(float shieldValue)
    {
        _CurrentShield += shieldValue;
        _statusUI.UpdateUI(this);
    }

	public override void ReviveProc(int revivalHP, bool isFullHP = false)
	{
		base.ReviveProc(revivalHP, isFullHP);
		_tombRenderer.enabled = false;
		_spineRenderer.enabled = true;
		PlayerManager._Instance._DiedPlayerCount--;
		gameObject.SetActive(true);
	}

	public override void DeathProc()
	{
		base.DeathProc();
		_tombRenderer.enabled = true;
		_spineRenderer.enabled = false;
		PlayerManager._Instance._DiedPlayerCount++;
		gameObject.SetActive(true);
		_isLive = false;
	}
	/*	public override float AttackCharacter(Character defenser, float damage)
		{
			_animator.SetTrigger("Attack");
			return AttackCharacter(defenser, damage);
		}*/



	#region BuffSystem

	public void GetDmgBuff(Character target, float damage)
	{
		_CurrentDamage += damage * 0.5f;
	}

	#endregion

	#region Passive

	public void ActivePassive(int caster)
	{
		switch (caster)
		{
			case 0:
				break;
			case 1:
				//Berserker
				BerserkerPassive();
				break;
			case 2:
				//Archer
				ArcherPassive();
				break;
			case 3:
				//Knight
				KnightPassive(10);
				break;
			case 4:
				//Wizard: 사용 X
				break;
			case 5:
				//Shaman
				ShamanPassive();
				break;
			case 6:
				//Wiseman
				WisemanPassive();
				break;

			default:
				break;
		}
	}


	private void BerserkerPassive()
	{
		if (_CurrentHp < _MaxHp * 0.5) //일정 이하 수치로 체력 내려갈 경우
		{
			//턴 시작시 카드 추가 수급 가능
			if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
			{
				Debug.Log("Berserker Passive : 카드 추가 수급");
				CardManager._Instance.CardToHand(1);
			}
		}
		if(_CurrentHp < _MaxHp * 0.25)
        {
			//턴 시작시 카드 추가 수급 가능
			if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
			{
				Debug.Log("Berserker Passive : 카드 추가 수급");
				CardManager._Instance.CardToHand(1);
			}
		}
	}

	private void ArcherPassive()
	{
        //플레이어 턴시작시 랜덤 적 하나에게 디버프: 약점1 부여함

        Enemy obj = PathFinder._Instance.EnemyInDistance(this.transform.position, PathFinder._Instance._maxRoadLenght);
        BuffManager._Instance.ActiveBuff(0, 1, obj);
    }

	private void KnightPassive(float value)
	{
		//게임 시작시 자신에게 쉴드 부여
		if(TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
        {
			_currentShield = 0;
			this.AddSheild(value);
		}
	}

	private void ShamanPassive()
	{
		//한번 죽을 정도로 큰 피해를 받았을 때 1로 살아남는다.
		if (_canShamanSave)
		{
			if (_CurrentHp <= 0)
			{
				_CurrentHp = 1;
				_canShamanSave = false;
			}
		}
	}

	private void WisemanPassive()
	{
		if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
		{
			PlayerCharacter obj = null;
			obj = PathFinder._Instance.WhichInDistance(this.transform.position, 1);
			obj.DamagedCharacter(-8);
			this.DamagedCharacter(-8);
		}
	}


	#endregion
}
