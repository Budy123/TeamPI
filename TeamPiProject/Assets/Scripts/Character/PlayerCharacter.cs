using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCharacter : Character
{
    [Header("Shield Option")]
    [SerializeField] private float _maxShield;
    public float _MaxShield => _maxShield;

    [SerializeField] private float _currentShield;
    public float _CurrentShield { get { return _currentShield; } set { _currentShield = Mathf.Clamp(value, 0, _MaxShield); } }

    [Header("UI Option")]
    public StatusUI _statusUI;
    private SpecialMoveData _smData;
    [SerializeField] private Sprite _facecut;

    public int _casterID;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateUI(this);
        _statusUI.SetFace(_facecut);
        _smData = _statusUI.gameObject.GetComponent<SpecialMoveData>();
        _smData._casterID = _casterID;
    }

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
