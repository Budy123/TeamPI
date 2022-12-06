using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TagUEvent
{
    [System.Serializable]
    public class Parameter
    {
        public enum ParamType { Damage = 1, Distance, Buff, RemainedTurn, Shield, CardCount, Hp, Ap };
        public ParamType _type;
        public int _data;
    }
    public string _tag;
	public List<Parameter> _params;
    public int _order;
	public UnityEvent _methods;
    public bool _traceCursor;

    public void InvokeMethods()
    {
        _methods.Invoke();
    }

	//리스트 스택 변환
	public static Stack<TagUEvent> ListToStack(List<TagUEvent> list)
	{
		Stack<TagUEvent> stack = new Stack<TagUEvent>();

		for (int i = 0; i < list.Count; i++)
			stack.Push(list[i]);
		return stack;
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

    public bool isEquip;

    public int _grade;
    public int _caster; //시전 직업
    public int _cost; //ap비용

    public float _percentage = 0; //뽑힐 확률

    public TagUEvent.Parameter GetParameter(TagUEvent uEvent, TagUEvent.Parameter.ParamType type)
    {
        for (int i = 0; i < uEvent._params.Count; i++)
        {
            if (uEvent._params[i]._type == type)
                return uEvent._params[i];
        }

        return null;
    }
}

[CreateAssetMenu(fileName = "CardItemSObject", menuName = "Scriptable Object/CardItemSObject")]
public class CardItemSObject : ScriptableObject { public List<CardItem> items; }