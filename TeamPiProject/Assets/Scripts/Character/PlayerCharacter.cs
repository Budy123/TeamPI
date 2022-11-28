using System;
using System.Collections;
using System.Collections.Generic;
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

	[Header("ETC")]
    public int _casterID;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateUI(this);
        _statusUI.SetFace(_facecut);
        _smData = _statusUI.gameObject.GetComponent<SpecialMoveData>();
        _smData._casterID = _casterID;
		_tombRenderer = GetComponent<SpriteRenderer>();
		if(_tombRenderer == null) gameObject.AddComponent<SpriteRenderer>();
		_tombRenderer.enabled = false;
		_tombRenderer.sprite = _tombSprite;
		_spineRenderer.enabled = true;
    }

    protected override void Update() 
    {
        base.Update();
		if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
			ActivePassive(_casterID);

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

		if(_CurrentHp <= 0) DeathProc();

        _statusUI.UpdateUI(this);

		return finalDamage;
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
		PlayerManager._Instance._diedPlayerCount--;
	}

	public override void DeathProc()
	{
		base.DeathProc();
		_tombRenderer.enabled = true;
		_spineRenderer.enabled = false;
		PlayerManager._Instance._diedPlayerCount++;
	}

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
				//Archer
				ArcherPassive();
				break;
			case 2:
				//Berserker
				BerserkerPassive(30);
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

	private void ArcherPassive()
	{
		//전투 시작할 때 적 랜덤 1인에게 타겟팅이 되고, 그 적에겐 추가 대미지가 붙는다.
	}

	private void BerserkerPassive(float limit)
	{
		if (_CurrentHp < limit) //일정 이하 수치로 체력 내려갈 경우
		{
			//턴 시작시 카드 추가 수급 가능
			if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
			{
				Debug.Log("Berserker Passive : 카드 추가 수급");
				CardManager._Instance.CardToHand(1);
			}
		}
	}

	private void KnightPassive(float value)
	{
		//게임 시작시 자신에게 쉴드 부여
		this.AddSheild(value);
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
		//스테이지 진입 시 장비 카드 세장 중 한 장을 골라서 부여.
		if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
		{

		}
	}


	#endregion
}
