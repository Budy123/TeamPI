using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfo : MonoBehaviour
{
    public Image _icon;
    public int _round;

    private void Awake()
    {
        _icon = GetComponent<Image>();
    }

    private void Update()
    {
        while (TurnManager._Instance._Round > 0)
        {
            if(TurnManager._Instance._state == Condition.PLAYER_TURN)
            {
                _round--;

                if(_round < 1)
                {
                    Destroy(this);
                }
            }
        }
    }

    public void Init(Character character, int round)
    {
        _round = round;
        Execute(character);
    }

    public void Execute(Character character)
    {
        character._buffList.Add(this);
    }
}
