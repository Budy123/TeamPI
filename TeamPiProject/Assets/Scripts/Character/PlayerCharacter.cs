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

            public void SetUITransform(RectTransform rect) { _ui = rect; }
            public void SetUI() { _ui.sizeDelta = new Vector2(_width, _height); _ui.anchoredPosition = new Vector2(_posX, _posY); }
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
    public SpecialMoveIndicator smIndicator;

<<<<<<< Updated upstream
=======
	[Header("Passive Option")]
    [SerializeField] private bool _canShamanSave = true;

>>>>>>> Stashed changes
    public int _casterID;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateUI(this);
        _statusUI.SetFace(_facecut);
        _smData = _statusUI.gameObject.GetComponent<SpecialMoveData>();
        _smData._casterID = _casterID;
    }

<<<<<<< Updated upstream
=======
    protected override void Update() 
    {
        base.Update();
    }

>>>>>>> Stashed changes
    public override void HitCharacter(Character attacker, float damage)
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

        _statusUI.UpdateUI(this);
    }

    public void AddSheild(float shieldValue)
    {
        _CurrentShield += shieldValue;
        _statusUI.UpdateUI(this);
    }
}
