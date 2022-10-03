using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using System;

public class CardInfo : MonoBehaviour
{
    [SerializeField] SpriteRenderer _cardBackground; //카드 배경
    [SerializeField] SpriteRenderer _characterImage; //카트 기타 이미지
    [SerializeField] TMP_Text _nameTMP; //이름
    [SerializeField] TMP_Text _descriptionTMP; //설명

    public CardItem _cardItem;

    public PosRotSc _originPosRotSc;

    static bool _isCardUp = false;

    void Update()
    {
        if (_isCardUp)
        {
            if (Input.GetMouseButtonDown(0))
            {
                //카드가 선택되어 올라가있을 때 다른곳 클릭하면 핸드 재정렬
                CardManager._Instance.SetOriginOrderCM();
                CardManager._Instance.HandAlignment();

                _isCardUp = false;
            }
        }
    }

    public void MakeCard(CardItem cardItem)
    {
        _cardItem = cardItem;

        //카드: 이미지, 이름, 설명 설정
        _characterImage.sprite = _cardItem._sprite;
        _nameTMP.text = _cardItem._name;
        _descriptionTMP.text = _cardItem._description;
    }

    #region MouseEvent

    private void OnMouseUpAsButton()
    {
        _isCardUp = true;
        CardManager._Instance.GetCardEnlarge(this);
    }

    private void OnMouseEnter()
    {
        if (!_isCardUp)
            CardManager._Instance.GetCardEnlarge(this);
    }

    private void OnMouseExit()
    {
        if (!_isCardUp)
            CardManager._Instance.GetCardSmall(this);
    }

    #endregion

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
