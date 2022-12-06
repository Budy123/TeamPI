using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfo : MonoBehaviour
{
    [SerializeField] Image _icon;       //아이콘이미지
    public int _round;
    [SerializeField] NumberUI _roundText;        //지속 라운드 text
    [SerializeField] BuffItem _buffItem;
    public int _type;

    private void Start()
    {
        _icon = GetComponent<Image>();
    }
    private void Update()
    {
        _roundText.UpdateUI(_round);
        if(_round > 0)
        {
            if (TurnManager._Instance._curTurn == Condition.PLAYER_TURN)
                _round--;
        }
    }

    public BuffInfo MakeBuff(BuffItem buffItem,int type, int round)
    {
        _buffItem = buffItem;
        _type = type;
        _round = round;
        _icon.sprite = _buffItem._icon;

        return this;
    }
}
