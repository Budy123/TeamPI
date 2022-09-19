using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCharacter : MonoBehaviour
{
    /*´ëÃæ ´À³¦¸¸ ³»º½...¸¹ÀÌ ¶â¾î °íÄ¥ µí*/

    [Header("hp/mp option")]

    [Space(3)]

    [SerializeField] float _maxHp = 70f;
    [SerializeField] float _currentHp = 70f;

    [SerializeField] float _maxMp = 70f;
    [SerializeField] float _currentMp = 70f;

    [SerializeField] float _speed = 10f;
    Vector3 _tilePos, _transPos, _targetPos;

    bool _isCharacterClicked = false;
    bool _isTileClicked = false;

    void Start()
    {
        _currentHp = _maxHp;
        _currentMp = _maxMp;
    }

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
    void MoveToTarget()
    {
        transform.position = Vector3.MoveTowards(transform.position, _targetPos, Time.deltaTime * _speed);
    }
    void cancel()
    {
        _isCharacterClicked = false;
        _isTileClicked = false;
    }
}
