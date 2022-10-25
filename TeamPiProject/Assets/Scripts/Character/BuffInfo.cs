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
