using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectTarget : MonoBehaviour
{
    //타겟 종류 지정
    public Target _target;

    //애니메이션, 스프라이트 렌더러
    Animator _animation;
    SpriteRenderer _spriteRenderer;

    public SelectTarget[] _chars;

    void Start()
    {
        _animation = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (TargetManager._Instance._currentTarget == _target)
            OnSelect();
        else
            NotOnSelect();
    }

    private void OnMouseUpAsButton()
    {
        //지정된 타겟을 현재 타겟으로 보여줌
        TargetManager._Instance._currentTarget = _target;
        OnSelect();

        for (int i = 0; i < _chars.Length; i++)
        {
            if (_chars[i] != this) _chars[i].NotOnSelect();
        }
    }

    void OnSelect()
    {
        _spriteRenderer.color = new Color(255 / 255f, 10 / 255f, 10 / 255f, 255 / 255f);
    }

    void NotOnSelect()
    {
        _spriteRenderer.color = new Color(255 / 255f, 255 / 255f, 255 / 255f, 255 / 255f);
    }
}
