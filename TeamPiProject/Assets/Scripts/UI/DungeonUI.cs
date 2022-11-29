using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Spine.Unity;
using UnityEngine.SceneManagement;


public class DungeonUI : MonoBehaviour
{
    //map
    [SerializeField] private List<string> _stageString = new List<string>();
    [SerializeField] private List<Transform> _markPos = new List<Transform>();
    [SerializeField] private float _moveSpeed = 0.3f;
    [SerializeField] private GameObject _clearMark = null;
    [SerializeField] private GameObject _pinMark = null;

    //events
    [SerializeField] private List<GameObject> _eventList = new List<GameObject>();
    [SerializeField] private Text _getItemText = null;
    [SerializeField] private GameObject _eventChoicUI = null;

    //recovery
    [SerializeField] private GameObject _OptionUI = null;
    [SerializeField] private GameObject _RecoveryUI = null;
    [SerializeField] private List<Transform> _RecoveryPos = new List<Transform>();
    [SerializeField] private List<SkeletonGraphic> _skeletonGraphics = new List<SkeletonGraphic>();
    [SerializeField] private List<SkeletonGraphic> _activeSkeleton = new List<SkeletonGraphic>();
    private List<SkeletonGraphic> _graphicsForActive = new List<SkeletonGraphic>();

    //shop
    [SerializeField] private GameObject _goldIsShort = null;
    [SerializeField] private GameObject _ShopUI = null;
    [SerializeField] private List<Transform> _cardPos = new List<Transform>();
    [SerializeField] private List<NumberUI> _goldUI = new List<NumberUI>();
    private List<int> _cardPrice = new List<int>();
    [SerializeField] private CardItemSObject _itemSObject;
    [SerializeField] GameObject _cardPrefab;
    private List<CardItem> _equipmentCardList = new List<CardItem>();
    private List<CardItem> _jobCardList_Normal = new List<CardItem>();
    private List<CardItem> _jobCardList_Rare = new List<CardItem>();

    private void Start()
    {
        Set_CardList();
        if (DontDestroyData._Instance._CurStage == 0)
        {
            Invoke("SetMark", 1f);
            Invoke("NextScene", 3f);
            DontDestroyData._Instance._CurStage++;
        }
        else if (DontDestroyData._Instance._CurStage == 1)
        {
            int rand = Random.Range(0, 4);
            _eventList[rand].SetActive(true);
            _eventChoicUI.SetActive(true);
            Invoke("SetMark", 1f);
            Invoke("NextScene", 3f);
        }

    }

    #region Map

    private void SetMark()
    {
        if(DontDestroyData._Instance._CurStage > 0)
        {
            //진행된 스테이지 수만큼 클리어마크 생성
            for (int i = 0; i < DontDestroyData._Instance._CurStage; i++)
            {
                var markObject = Instantiate(_clearMark, _markPos[i].position, Static.QI, _markPos[i]);
            }
            //현재 스테이지에서 다음 스테이지로 핀마크 이동
            _pinMark.transform.DOMove(_markPos[DontDestroyData._Instance._CurStage].position, _moveSpeed);
        }
        else
            _pinMark.transform.DOMove(_markPos[0].position, _moveSpeed);
    }

    private void NextScene()
    {
        SceneManager.LoadScene(_stageString[DontDestroyData._Instance._CurStage]);
    }

    #endregion

    #region Option
    public void OptionOn()
    {
        _OptionUI.SetActive(true);
    }

    public void OptionOff()
    {
        _OptionUI.SetActive(false);
    }

    #endregion

    #region Events
    public void BackToMap()
    {
        for(int i = 0; i<_eventList.Count; i++)
        {
            _eventList[i].SetActive(false);
        }
    }

    public void OpenChest(int percentage)
    {
        int random = Random.Range(0, 100);

        if (random < percentage)
        {
            Gold(400);
        }
        else if(random > percentage)
        {
            HP(-10);
        }
    }

    public void YoungLady()
    {
        Gold(400);
        //캐릭터 중 랜덤 1인 체력 20퍼 감소
        HP(-20);
    }

    public void OldLady()
    {
        Get_EquipCard(1);
        Gold(-100);
    }

    public void Buy(int percentage)
    {
        int random = Random.Range(0, 100);

        if(random < percentage)
        {
            Get_EquipCard(1);
            BackToMap();
        }
        else if (random > percentage)
        {
            Gold(-100);
        }
    }

    public void HelpHim()
    {
        if (!canBuy(-200))
        {
            return;
        }
        else
        {
            Gold(-200);
            Get_EquipCard(1);
            HP(10);
        }
    }

    private bool Gold(int value)
    {
        if(!canBuy(value))
        {
            Debug.Log("Can't buy thing : Gold.");
            return false;
        }
        else
            DontDestroyData._Instance.SetGold(value);
        return true;
    }

    private bool canBuy(int value)
    {
        if (DontDestroyData._Instance._CurrentGold + value < 0)
        {
            ProductionUI._Instance.ActiveFadeOut(_goldIsShort);
            Debug.Log("Can't buy thing : Gold.");
            return false;
        }
        else
            return true;
    }

    private void HP(int percentage)
    {
        for (int i = 0; i< DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            DontDestroyData._Instance._ChosenCaster[i]._CurrentHp += percentage;
        }
    }
    private void Get_EquipCard(int value)
    {
        for (int j = 0; j <= value; j++)
        {
            _equipmentCardList[j]._percentage++;
            string getCardText = _equipmentCardList[j]._name + "장비 카드가 덱에 추가되었습니다.";
            GetItemText(getCardText);
            Debug.Log(getCardText);
        }
    }

    private void GetItemText(string text)
    {
        _getItemText.text = text;
        ProductionUI._Instance.ActiveFadeOut(_getItemText.GetComponent<GameObject>());
    }

    #endregion

    #region Recovery

    public void RecoveryOn()
    {
        _RecoveryUI.SetActive(true);
        ShowCharactersRecover(true);
        HP(20);
    }

    public void RecoveryOff()
    {
        _RecoveryUI.SetActive(false);
        ShowCharactersRecover(false);
    }

    private void ShowCharactersRecover(bool active)
    {
        if(active)
        {
            for (int i = 0; i < DontDestroyData._Instance._ChosenCaster.Count; i++)
            {
                int caster = DontDestroyData._Instance._ChosenCaster[i]._casterID;
                SkeletonGraphic graphics = Instantiate(_skeletonGraphics[caster], _RecoveryPos[i].transform.position, Static.QI, _RecoveryPos[i]);
                _activeSkeleton.Add(graphics);
            }
        }
        else if (!active)
        {
            for(int i = 0; i<_activeSkeleton.Count; i++)
            {
                SkeletonGraphic graphics = _activeSkeleton[i];
                _activeSkeleton.RemoveAt(0);
            }
        }
    }

    #endregion

    #region Shop

    public void ShopOn()
    {
        _ShopUI.SetActive(true);
        DisplayPrice();
        SetShop();
    }

    public void ShopOff()
    {
        _ShopUI.SetActive(false);
        DontDestroyData._Instance._CurStage++;
    }


    public void GetEquipCard_Normal(int num)
    {
        if (!canBuy(-_cardPrice[num]))
        {
            return;
        }
        else
        {
            Gold(-_cardPrice[num]);
            _equipmentCardList[num]._percentage++;
            string getCardText = _equipmentCardList[num]._name + "직업 카드가 덱에 추가되었습니다.";
            GetItemText(getCardText);
            Debug.Log(getCardText);
        }
    }
    public void GetJobCard_Normal(int num)
    {
        if (!canBuy(-_cardPrice[num + 5]))
        {
            return;
        }
        else
        {
            Gold(-_cardPrice[num + 5]);
            _jobCardList_Normal[num]._percentage++;
            string getCardText = _jobCardList_Normal[num]._name + "직업 카드가 덱에 추가되었습니다.";
            GetItemText(getCardText);
            Debug.Log(getCardText);
        }
    }

    public void GetJobCard_Rare(int num)
    {
        if (!canBuy(-_cardPrice[num + 8]))
        {
            return;
        }
        else
        {
            Gold(-_cardPrice[num] + 8);

            _jobCardList_Rare[num]._percentage++;
            string getCardText = _jobCardList_Rare[num]._name + "직업 카드가 덱에 추가되었습니다.";
            GetItemText(getCardText);
            Debug.Log(getCardText);
        }
    }

    private void DisplayPrice()
    {
        for (int i = 0; i < _goldUI.Count; i++)
        {
            int random = 0;

            if (i<5)
            {
                random = Random.Range(200, 300);
                _cardPrice.Add(random);
            }
            else if(i>4 && i<8)
            {
                random = Random.Range(260, 340);
                _cardPrice.Add(random);
            }
            else
            {
                random = Random.Range(380, 420);
                _cardPrice.Add(random);
            }
        }

        for (int i = 0; i<_goldUI.Count; i++)
        {
            _goldUI[i].UpdateUI(_cardPrice[i]);
        }
    }

    private void Set_CardList()
    {
        _equipmentCardList = new List<CardItem>(100);
        _jobCardList_Normal = new List<CardItem>(100);
        _jobCardList_Rare = new List<CardItem>(100);

        //장비카드 리스트 만듦
        for (int i = 0; i < _itemSObject.items.Count; i++)
        {
            CardItem cardItem = _itemSObject.items[i];
            if (cardItem._caster == 0)
            {
                _equipmentCardList.Add(cardItem);
            }
            else if (cardItem._caster != 0 && cardItem._grade == 1)
            {
                _jobCardList_Normal.Add(cardItem);
            }
            else if (cardItem._caster != 0 && cardItem._grade == 2)
            {
                _jobCardList_Rare.Add(cardItem);
            }
        }

        //장비 리스트 내 카드 무작위 섞기
        for (int i = 0; i < _equipmentCardList.Count; i++)
        {
            int rand = Random.Range(i, _equipmentCardList.Count);
            CardItem temp = _equipmentCardList[i];
            _equipmentCardList[i] = _equipmentCardList[rand];
            _equipmentCardList[rand] = temp;
        }
        for (int i = 0; i < _jobCardList_Normal.Count; i++)
        {
            int rand = Random.Range(i, _jobCardList_Normal.Count);
            CardItem temp = _jobCardList_Normal[i];
            _jobCardList_Normal[i] = _jobCardList_Normal[rand];
            _jobCardList_Normal[rand] = temp;
        }
        for (int i = 0; i < _jobCardList_Rare.Count; i++)
        {
            int rand = Random.Range(i, _jobCardList_Rare.Count);
            CardItem temp = _jobCardList_Rare[i];
            _jobCardList_Rare[i] = _jobCardList_Rare[rand];
            _jobCardList_Rare[rand] = temp;
        }
    }

    private void SetShop()
    {
        for (int i = 0; i < _cardPos.Count / 2; i++)
        {
            var cardObject = Instantiate(_cardPrefab, _cardPos[i].position, Static.QI, _cardPos[i]);
            var card = cardObject.GetComponent<CardInfo>();
            card.MakeCard(_equipmentCardList[i]);
        }
        for (int i = _cardPos.Count / 2; i < _cardPos.Count - 2; i++)
        {
            var cardObject = Instantiate(_cardPrefab, _cardPos[i].position, Static.QI, _cardPos[i]);
            var card = cardObject.GetComponent<CardInfo>();
            card.MakeCard(_jobCardList_Normal[i]);
        }
        for (int i = _cardPos.Count - 2; i < _cardPos.Count; i++)
        {
            var cardObject = Instantiate(_cardPrefab, _cardPos[i].position, Static.QI, _cardPos[i]);
            var card = cardObject.GetComponent<CardInfo>();
            card.MakeCard(_jobCardList_Rare[i]);
        }
    }

    #endregion
}
