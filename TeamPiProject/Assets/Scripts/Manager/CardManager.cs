using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;
using FMODUnity;

public class CardManager : SingleTone<CardManager>
{
    [SerializeField] CardItemSObject _itemSObject;
    [SerializeField] GameObject _cardPrefab; //카드 프리팹 참조

    [Range(0, 5)]
    [SerializeField] float _cardSize = 3.0f; //카드 사이즈
    [SerializeField] float _enLargeHeight = -0.3f; //카드 확대 높이
    [SerializeField] float _enLargeSize = 4.5f; //카드 확대 사이즈

    [SerializeField] Transform _cardSpawnPoint; //뽑힌 카드 생성 지점
    [SerializeField] Transform _handLeftEnd; //핸드 좌측 끝
    [SerializeField] Transform _handRightEnd; //핸드 우측 끝
    [SerializeField] private Transform _GenerateTransform; // 카드 생성 지점
    [SerializeField] List<CardInfo> _myCardInHand; //핸드 리스트

    [SerializeField] List<CardItem> _cardDeck; //덱

    public Sprite _jobCardFrameSprite;
    public Sprite _equipmentCardFrameSprite;

    public SoundManager.SoundEventDatas _soundEvents;  

    CardInfo _selectCard;
    public StudioEventEmitter _drawEmitter;
    public StudioEventEmitter _useEmitter;

    void Start()
    {
        SuffleCardInDeck();
    }

    public void DoCard()
    {
        CardInfo card = _selectCard;
        var targetCard = _myCardInHand;
        targetCard.Remove(card);
        card.transform.DOKill();
        DestroyImmediate(card.gameObject);
        HandAlignment();
    }

	public void RemoveCard(int index)
	{
        var targetCard = _myCardInHand;
        CardInfo card = targetCard[index];
		targetCard.RemoveAt(index);
		card.transform.DOKill();
		DestroyImmediate(card.gameObject);
		HandAlignment();
	}

    public int HandCount()
    {
        return _myCardInHand.Count;
    }

	void SuffleCardInDeck()
    {
        _cardDeck = new List<CardItem>(100);


        //덱에 카드를 확률만큼 채움
        for (int i = 0; i<_itemSObject.items.Count; i++)
        {
            CardItem cardItem = _itemSObject.items[i];
            for(int j = 0; j< DontDestroyData._Instance._ChosenCaster.Count; j++)
            {
                if(DontDestroyData._Instance._ChosenCaster[j]._casterID == cardItem._caster)
                {
                    for (int k = 0; k < cardItem._percentage; k++)
                        _cardDeck.Add(cardItem);
                }
            }
        }


        //확률만큼 채워진 카드를 무작위로 섞어줌
        for (int i = 0; i<_cardDeck .Count; i++)
        {
            int rand = Random.Range(i, _cardDeck.Count);
            CardItem temp = _cardDeck[i];
            _cardDeck[i] = _cardDeck[rand];
            _cardDeck[rand] = temp;
        }
    }


    public CardItem DecForHand()
    {
        //덱 리스트에 할당된 카드 전부 사용시 다시 지정된 확률만큼 할당함
        if (_cardDeck.Count == 0)
            SuffleCardInDeck();

        //덱 리스트 0번 부터 순서대로 핸드로 옮김
        CardItem item = _cardDeck[0];
        _cardDeck.RemoveAt(0);
        return item;

    }

    //ap소모하여 카드를 핸드 리스트에 집어넣음
    public void AddCardToHand()
    {
        if (DataController._Instance.ComsumeAP())
        {
            CardToHand(1);
			_drawEmitter.EventReference = _soundEvents.GetSoundEventData("CardDraw")._soundEvent;
			_drawEmitter.Play();
		}
        else
            Debug.Log("No AP - Add card to hand");
    }

    //카드를 핸드 리스트에 집어넣고, 핸드에 정렬함 (기능)
    public void CardToHand(int num)
    {
        for (int i = 0; i < num; i++)
        {
            var cardObject = Instantiate(_cardPrefab, _cardSpawnPoint.position, Static.QI, _GenerateTransform);
            var card = cardObject.GetComponent<CardInfo>();
            card.MakeCard(DecForHand());
            _myCardInHand.Add(card);

            //SetOriginOrderCM();

            HandAlignment();
        }
    }

    //카드 객체마다 sorting order in layer를 TMPOrderInLayer._howManyMulOrder만큼 띄워 정렬함
    public void SetOriginOrderCM()
    {
        int count = _myCardInHand.Count;
        for(int i = 0; i<count; i++)
        {
            var targetCard = _myCardInHand[i];
            //targetCard?.GetComponent<TMPOrderInLayer>().SetOriginLayerOrder(i);
        }
    }


    //핸드의 카드를 정렬함
    public void HandAlignment()
    {
        List<PosRotSc> handCardPRS = new List<PosRotSc>();

        handCardPRS = Alignment(_handLeftEnd, _handRightEnd, _myCardInHand.Count, 0.5f, Vector3.one * _cardSize);

        var ItargetCard = _myCardInHand;
        for(int i =0; i<ItargetCard.Count; i++)
        {
            var targetCard = ItargetCard[i];

            targetCard._originPosRotSc = handCardPRS[i];
            targetCard.MoveTransform(targetCard._originPosRotSc, true, 0.7f);
        }
    }

    //핸드의 카드를 간격 정렬
    List<PosRotSc> Alignment (Transform leftT, Transform rightT, int objCount, float height, Vector3 scale)
    {
        float[] objLerps = new float[objCount];
        List<PosRotSc> results = new List<PosRotSc> (objCount);

        //핸드로 뽑힌 카드 사이 간격 조정
        switch(objCount)
        {
            case 1: objLerps = new float[] { 0.5f }; break;
            case 2: objLerps = new float[] { 0.27f, 0.73f }; break;
            case 3: objLerps = new float[] { 0.1f, 0.5f, 0.9f }; break;
            default:
                float interval = 1f / (objCount - 1);
                for (int i = 0; i < objCount; i++)
                    objLerps[i] = interval * i;
                break;
        }

        //차후 수정 필요
        for (int i = 0; i< objCount; i++)
        {
            var targetPos = Vector3.Lerp(leftT.position, rightT.position, objLerps[i]);
            var targetRot = Static.QI;
            if(objCount >= 4)
            {
                float curve = Mathf.Sqrt(Mathf.Pow(height, 2) - Mathf.Pow(objLerps[i] = 0.5f, 2));
                curve = height >= 0 ? curve : -curve;
                targetPos.y += curve;
                targetRot = Quaternion.Slerp(leftT.rotation, rightT.rotation, objLerps[i]);
            }
            results.Add(new PosRotSc(targetPos, targetRot, scale));
        }

        return results;
    }


    #region ETCFunction


    //커서 얹으면 커지고 올라옴
    public void GetCardEnlarge(CardInfo card)
    {
        _selectCard = card;
        CardEnlargement(true, card);
    }

    //커서 안 얹으면 원래대로 돌아감
    public void GetCardSmall(CardInfo card)
    {
        CardEnlargement(false, card);
    }

    //카드 확대, 올리기 함수
    void CardEnlargement(bool isEnlarge, CardInfo card)
    {
        if (isEnlarge)
        {
            Vector3 enlargePos = new Vector3(card._originPosRotSc._position.x, card._originPosRotSc._position.y + _enLargeHeight, -10f);

            card.MoveTransform(new PosRotSc(enlargePos, Static.QI, Vector3.one * _enLargeSize), true, 0.2f);
        }
        else
            card.MoveTransform(card._originPosRotSc, true, 0.4f);
        //card.GetComponent<TMPOrderInLayer>().SetCardMostFront(isEnlarge);
    }

    #endregion
}
