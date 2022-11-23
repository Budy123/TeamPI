using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;


public class DungeonUI : MonoBehaviour
{
    [SerializeField] private List<GameObject> _eventList = new List<GameObject>();
    [SerializeField] private GameObject _OptionUI = null;
    [SerializeField] private GameObject _RecoveryUI = null;
    [SerializeField] private List<Transform> _RecoveryPos = new List<Transform>();
    [SerializeField] private List<SkeletonGraphic> _skeletonGraphics = new List<SkeletonGraphic>();
    private List<SkeletonGraphic> _graphicsForActive = new List<SkeletonGraphic>();
    [SerializeField] private GameObject _ShopUI = null;
    [SerializeField] private CardItemSObject _itemSObject;
    private List<CardItem> _equipmentCardList = new List<CardItem>();


    private void Start()
    {
        Set_EquipmentCard();
    }

    #region ActiveBtn
    public void OptionOn()
    {
        _OptionUI.SetActive(true);
    }

    public void OptionOff()
    {
        _OptionUI.SetActive(false);
    }

    public void RecoveryOn()
    {
        _RecoveryUI.SetActive(true);
        ShowCharactersRecover(true);
    }

    public void RecoveryOff()
    {
        _RecoveryUI.SetActive(false);
        ShowCharactersRecover(false);
    }


    public void ShopOn()
    {
        _ShopUI.SetActive(true);
    }

    public void ShopOff()
    {
        _ShopUI.SetActive(false);
    }
    #endregion

    private void ShowCharactersRecover(bool active)
    {
        for (int i = 0; i < DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            if (active)
            {
                int caster = DontDestroyData._Instance._ChosenCaster[i]._casterID;
                SkeletonGraphic obj = Instantiate(_skeletonGraphics[caster], _RecoveryPos[i].transform.position, Static.QI, GameObject.FindGameObjectWithTag("Canvas").transform);
                _graphicsForActive.Add(obj);
            }
            else if (!active)
            {
                Destroy(_graphicsForActive[i]);
                _graphicsForActive.Remove(_graphicsForActive[i]);
            }
        }
    }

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
        Get_EquipmentCard(1);
        Gold(-100);
    }

    public void Buy(int percentage)
    {
        int random = Random.Range(0, 100);

        if(random < percentage)
        {
            Get_EquipmentCard(1);
            BackToMap();
        }
        else if (random > percentage)
        {
            Gold(-100);
        }
    }

    public void HelpHim()
    {
        Gold(-200);
        Get_EquipmentCard(1);
        HP(10);
    }

    public void Get_EquipmentCard(int value)
    {
        //장비 리스트 내 카드 무작위 선출
        for (int i = 0; i < _equipmentCardList.Count; i++)
        {
            int rand = Random.Range(i, _equipmentCardList.Count);
            CardItem temp = _equipmentCardList[i];
            _equipmentCardList[i] = _equipmentCardList[rand];
            _equipmentCardList[rand] = temp;
        }

        for (int j = 0; j <= value; j++)
        {
            _equipmentCardList[j]._percentage++;
            string getCardText = _equipmentCardList[j]._name + "장비 카드가 덱에 추가되었습니다.";

            Debug.Log(getCardText);
        }
    }

    public void Set_EquipmentCard()
    {
        _equipmentCardList = new List<CardItem>(100);

        //장비카드 리스트 만듦
        for (int i = 0; i < _itemSObject.items.Length; i++)
        {
            CardItem cardItem = _itemSObject.items[i];
            if(cardItem._caster == 0)
            {
                _equipmentCardList.Add(cardItem);
            }
        }
    }

    public void Gold(int value)
    {
        DontDestroyData._Instance.SetGold(value);
    }

    public void HP(int percentage)
    {
        for (int i = 0; i< DontDestroyData._Instance._ChosenCaster.Count; i++)
        {
            DontDestroyData._Instance._ChosenCaster[i]._CurrentHp += percentage;
        }
    }
    #endregion
}
