using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardItem
{
    public string _name; //ÀÌ¸§
    public string _description; //¼³¸í
    public Sprite _sprite; //ÀÌ¹ÌÁö
    public float _percentage; //»ÌÈú È®·ü
}

[CreateAssetMenu(fileName = "CardItemSObject", menuName = "Scriptable Object/CardItemSObject")]
public class CardItemSObject : ScriptableObject { public CardItem[] items; }