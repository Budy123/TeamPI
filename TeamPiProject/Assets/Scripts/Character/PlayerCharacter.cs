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
    [SerializeField] private StatusUI _statusUI;
    [SerializeField] private Sprite _facecut;

    protected override void Start()
    {
        base.Start();
        _statusUI.UpdateUI(this);
        _statusUI.SetFace(_facecut);
    }

    /*´ëÃæ ´À³¦¸¸ ³»º½...¸¹ÀÌ ¶â¾î °íÄ¥ µí*/
    /*Vector3 _tilePos, _transPos, _targetPos;

    bool _isCharacterClicked = false;
    bool _isTileClicked = false;

    void Update()
    {
        if (_isCharacterClicked)
        {
            if (_isTileClicked)
                CalTargetPos();
            else
                cancel();
        }
        MoveToTarget();
    }

    void CalTargetPos()
    {
        _tilePos = Input.mousePosition;
        _transPos = Camera.main.ScreenToWorldPoint(_tilePos);
        _targetPos = new Vector3(_transPos.x, _transPos.y, 0);
    }

    void cancel()
    {
        _isCharacterClicked = false;
        _isTileClicked = false;
    }*/
}
