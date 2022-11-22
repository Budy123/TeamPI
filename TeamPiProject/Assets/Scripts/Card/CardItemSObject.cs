using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TagUEvent
{
    public string _tag;
	public List<int> _params;
    public int _order;
	public UnityEvent<int, List<int>> _methods;

	public void InvokeMethods()
    {
        _methods.Invoke(_order, _params);
    }
}

[System.Serializable]
public class CardItem
{
    [Tooltip("가장 위에 있는 요소가 가장 나중에 실행됩니다.(Stack)")]
    public List<TagUEvent> _methods;

    public string _name; //이름
    public string _description; //설명
    public Sprite _sprite; //이미지
    public Sprite _emblemSprite; //이미지

    public int _grade;
    public int _caster; //시전 직업
    public int _cost; //ap비용

    public float _percentage = 0; //뽑힐 확률
}

[CreateAssetMenu(fileName = "CardItemSObject", menuName = "Scriptable Object/CardItemSObject")]
public class CardItemSObject : ScriptableObject { public List<CardItem> items; }