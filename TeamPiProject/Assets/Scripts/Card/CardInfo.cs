using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using System;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class CardInfo : MonoBehaviour
{
    [SerializeField] SpriteRenderer _cardBackground; //카드 배경
    [SerializeField] SpriteRenderer _characterImage; //카트 기타 이미지
    [SerializeField] TMP_Text _nameTMP; //이름
    [SerializeField] TMP_Text _descriptionTMP; //설명

    public Stack<TagUEvent> _methods; //기능 함수

    public CardItem _cardItem;

    public PosRotSc _originPosRotSc;

    public bool CheckCaster(int caster)
    {
        return caster == _cardItem._caster;
    }

    #region MouseEvent
    
    /*private void OnMouseUpAsButton()
    {
        _isCardUp = true;
        if (!_isCardUp)
            CardManager._Instance.GetCardEnlarge(this);
        else if (_isCardUp)
            _isCardSecondClick = true;
    }*/
    
   /* private void OnMouseEnter()
    {
        _isMouseOnCard = true;
    
        if (!_isCardUp)
            CardManager._Instance.GetCardEnlarge(this);
    }
    
    private void OnMouseExit()
    {
        _isMouseOnCard = false;
    
        if (!_isCardUp)
            CardManager._Instance.GetCardSmall(this);
    }*/
    
    #endregion


    public void MakeCard(CardItem cardItem)
    {
        _cardItem = cardItem;

        //카드: 이미지, 이름, 설명 설정
        _characterImage.sprite = _cardItem._sprite;
        _nameTMP.text = _cardItem._name;
        _descriptionTMP.text = _cardItem._description;
        _methods = ListToStack(_cardItem._methods);
    }


    //리스트 스택 변환
    public Stack<TagUEvent> ListToStack(List<TagUEvent> list)
    {
        Stack<TagUEvent> stack = new Stack<TagUEvent>();

        for (int i = 0; i < list.Count; i++)
            stack.Push(list[i]);
        return stack;
    }

    //카드 동작 부드러운 움직임을 위함
    public void MoveTransform(PosRotSc prs, bool useDotween, float dotweenTime = 0)
    {
        if(useDotween)
        {
            transform.DOMove(prs._position, dotweenTime);
            transform.DORotateQuaternion(prs._rotation, dotweenTime);
            transform.DOScale(prs._scale, dotweenTime);
        }
        else
        {
            transform.position = prs._position;
            transform.rotation = prs._rotation;
            transform.localScale = prs._scale;
        }
    }
}
