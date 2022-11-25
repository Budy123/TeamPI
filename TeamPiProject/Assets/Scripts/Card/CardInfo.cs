using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEditor.ShaderGraph;

public class CardInfo : MonoBehaviour
{
    [SerializeField] Image _cardBackground; //카드 배경
    [SerializeField] Image _characterImage; //카트 기타 이미지
    [SerializeField] Image _emblemImage;
    [SerializeField] Image _cardFrame;
    [SerializeField] Text _nameTMP; //이름
    [SerializeField] Text _descriptionTMP; //설명
    [SerializeField] Text _costTMP;

    [SerializeField] Color _defaultColor;
    [SerializeField] Color _equipColor;

    public FMODUnity.StudioEventEmitter _emitter;

    public Stack<TagUEvent> _methods; //기능 함수

    public CardItem _cardItem;

    public PosRotSc _originPosRotSc;

    private Image cardCollider;

    private void Start()
    {
        cardCollider = GetComponent<Image>();
    }

    public void SetCardState(bool isSelected)
    {
        cardCollider.enabled = !isSelected;
    }

    public bool CheckCaster(int caster)
    {
        return caster == _cardItem._caster;
    }

    public void MakeCard(CardItem cardItem)
    {
        _cardItem = cardItem;

        //카드: 이미지, 이름, 설명 설정
        _characterImage.sprite = _cardItem._sprite;
        _nameTMP.text = _cardItem._name;
        _descriptionTMP.text = _cardItem._description;
        _methods = ListToStack(_cardItem._methods);
        _costTMP.text = _cardItem._cost.ToString();
        if (!cardItem.isEquip)
        {
            _descriptionTMP.color = _defaultColor;
			_emblemImage.sprite = _cardItem._emblemSprite;
		}
        else
        {
            _descriptionTMP.color = _equipColor;
        }
        _emblemImage.gameObject.SetActive(!cardItem.isEquip);
        _cardFrame.sprite = cardItem.isEquip ? CardManager._Instance._equipmentCardFrameSprite : CardManager._Instance._jobCardFrameSprite;

        Image coll = gameObject.GetComponent<Image>();
		coll.raycastTarget = false;
        Invoke("SetCollider", 0.25f);
    }

    public void SetCollider()
    {
		Image coll = gameObject.GetComponent<Image>();
        coll.raycastTarget = true;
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
