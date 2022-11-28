using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class BuffItem
{
    public Sprite _icon;       //아이콘이미지
    public int _type;         //상태 구분
    public int _isBuff;      //버프인지 디버프인지
}

[CreateAssetMenu(fileName = "BuffItemSObject", menuName = "BuffObject/BuffItemSObject")]
public class BuffItemSObject : ScriptableObject { public List<BuffItem> _items; }
