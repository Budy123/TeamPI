using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuffInfo : MonoBehaviour
{
    public Character _target;
    public Image _icon;
    public int _type;
    public int _round;
    public bool _isActive;

    private void Start()
    {
        Func(_type);
    }

    private void Awake()
    {
        _icon = GetComponent<Image>();
    }

    private void Update()
    {
        if (TurnManager._Instance._Round == _round)
        {
            UnExecute(_target);
        }
    }

    public void Init(Character character, int type, int round)
    {
        _type = type;
        _round = round;
        _isActive = true;
        _target = character;
        Execute(character);
    }

    public void Execute(Character character)
    {
        character._buffList.Add(this);
    }

    public void UnExecute(Character character)
    {
        character._buffList.Remove(this);
        Destroy(this);
    }

    public void Func(int type)
    {
        switch (type)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
        }
    }
}
