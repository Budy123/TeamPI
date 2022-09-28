using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class Card : MonoBehaviour
{
    [SerializeField] SpriteRenderer _cardBackground; //카드 배경
    [SerializeField] SpriteRenderer _characterImage; //카트 기타 이미지
    [SerializeField] TMP_Text _nameTMP; //이름
    [SerializeField] TMP_Text _descriptionTMP; //설명

    public CardItem _cardItem;

    public PosRotSc _originPosRotSc;

    public void MakeCard(CardItem cardItem)
    {
        _cardItem = cardItem;

        //카드: 이미지, 이름, 설명 설정
        _characterImage.sprite = _cardItem._sprite;
        _nameTMP.text = _cardItem._name;
        _descriptionTMP.text = _cardItem._description;
    }

    private void OnMouseEnter()
    {
        CardManager._Instance.CardMouseEnter(this);
    }

    private void OnMouseExit()
    {
        CardManager._Instance.CardMouseExit(this);
    }


    //카드 뽑기, 드래그 등 부드러운 움직임을 위함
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
