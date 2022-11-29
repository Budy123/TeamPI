using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using static BackgroundManager;

public class TextParser : MonoBehaviour
{
	[System.Serializable]
	public class UMData
	{
		public int _actionNumber;
		public bool _traceMouseCursor;
		public string _tag;
		[System.Serializable] public class CardAction : UnityEvent<int, List<int>> { }
		public CardAction _event;
	}

	[SerializeField] private UMData[] _methods;
	[SerializeField] private CardItemSObject _cardDatas;
	[SerializeField] private List<Sprite> _emblemSprites;
	[SerializeField] private List<Sprite> _ilustSprites;
	private Dictionary<string, int> _casterTable = new Dictionary<string, int>();
	public Dictionary<string, int> _CasterTable { get { return _casterTable; } }

	[Header("FileName")]
	public string _cardDataName;
	private void Start()
	{
		// 캐스터 테이블 할당
		_casterTable.Add("Berserker", 1);
		_casterTable.Add("Archer", 2);
		_casterTable.Add("Knight", 3);
		_casterTable.Add("Wizard", 4);
		_casterTable.Add("Shaman", 5);
		_casterTable.Add("WiseMan", 6);

		_cardDatas.items.Clear();
		ParseCardData(_cardDataName);

	}

	public string GetAssetPathWithAssetName(string name)
	{
		string[] names = name.Split('_');
		string returnValue = "Assets/Graphics/";
		for (int i = 0; i < names.Length - 1; i++)
		{
			returnValue += names[i] + "/";
		}
		returnValue += name + ".png";
		return returnValue;
	}

	public int GetUMData(int number)
	{
		for(int i = 0; i < _methods.Length; i++)
		{
			if (_methods[i]._actionNumber == number)
				return i;
		}

		return -1;
	}

	public List<int> ParamsToInts(List<TagUEvent.Parameter> paramList)
	{
		List<int> data = new List<int>();
		for (int i = 0; i < paramList.Count; i++)
		{
			data.Add(paramList[i]._data);
		}

		return data;
	}

	public Sprite GetSprite(List<Sprite> sprites, string name)
	{
		for(int i = 0; i < sprites.Count; i++)
		{
			if (sprites[i].name== name) return sprites[i];
		}

		return null;
	}

	// 대화 장소 상수
	const int CardCode = 0;
	const int CardName = 1;
	const int CardImage = 2;
	const int CardEmblem = 3;
	const int CardText = 4;
	const int CardCost = 5;
	const int CardGrade = 6;
	const int AbilityTypeStart = 7;
	const int AbilityColumnCount = 8;
	const int AbilityTypeCount = 3;
	const int AbilityCount = 2;
	public void ParseCardData(string _txtName)
	{
		TextAsset txtData = Resources.Load<TextAsset>(_txtName);

		string[] data = txtData.text.Split('\n');

		for (int i = 1; i < data.Length; i++)
		{
			string[] row = data[i].Replace("\"", "").Split('\t');
			if (row[CardCode].Equals("")) break;

			CardItem cardData = new CardItem();

			// 캐스터 및 카드 종류할당
			string[] cardCodes = row[CardCode].Split('_');
			if (cardCodes[0] == "JobCard")
			{
				cardData.isEquip = false;
				cardData._caster = _casterTable[cardCodes[1]];
			}
			else
			{
				cardData.isEquip = true;
				cardData._caster = 0;
			}

			// 그외 데이터 할당
			cardData._name = row[CardName];
			cardData._sprite = GetSprite(_ilustSprites, row[CardImage]);		 //AssetDatabase.LoadAssetAtPath(GetAssetPathWithAssetName(row[CardImage]), typeof(Sprite)) as Sprite;
			cardData._emblemSprite = GetSprite(_emblemSprites, row[CardEmblem]); //AssetDatabase.LoadAssetAtPath(GetAssetPathWithAssetName(row[CardEmblem]), typeof(Sprite)) as Sprite;
			cardData._description = row[CardText];
			cardData._cost = int.Parse(row[CardCost]);
			cardData._grade = int.Parse(row[CardGrade]);
			cardData._percentage = 1;
			cardData._methods = new List<TagUEvent>();
			

			// 어빌리티 설정
			for (int ac = 0; ac < AbilityCount; ac++)
			{
				int curAblPos = AbilityTypeStart + (ac * AbilityColumnCount); // 현재 어빌리티 시작 위치
				int curAblEndPos = curAblPos + AbilityColumnCount - 1; // 현재 어빌리티 끝 위치

				if (row[curAblPos] == "") // 만약 아무것도 없으면 종료
					break;

				int curOrder = int.Parse(row[curAblEndPos]); // 현재 어빌리티의 순서(order)
				int umIndex = GetUMData(int.Parse(row[curAblPos]));
				UnityEvent<int, List<int>> action = umIndex < 0 ? null : _methods[umIndex]._event; // 현재 어빌리티의 델리게이트
				List<TagUEvent.Parameter> actionParams = new List<TagUEvent.Parameter>(); // 현재 어빌리티의 파라미터들

				

				// 파라미터 획득
				for (int typeCount = 0; typeCount < AbilityTypeCount; typeCount++) // 타입 순회
				{
					int typeIndex = curAblPos + (typeCount * 2) + 1;
					string type = row[typeIndex]; // 파라미터 타입

					if (type == "")
						break;

					TagUEvent.Parameter umParam = new TagUEvent.Parameter();
					umParam._type = (TagUEvent.Parameter.ParamType)int.Parse(row[typeIndex]);
					umParam._data = int.Parse(row[typeIndex + 1]);
					actionParams.Add(umParam); // 타입이 존재할 경우 그 값을 파라미터에 추가
				}

				// 함수 할당
				int eventCount = cardData._methods.Count;
				if (eventCount < curOrder) // curOrder는 무조건 1이상. 이벤트 개수보다 오더가 작으면 생성, 크거나 같으면 넘어감.
				{
					cardData._methods.Add(new TagUEvent());
					cardData._methods[eventCount]._tag = _methods[umIndex]._tag;
					cardData._methods[eventCount]._traceCursor = _methods[umIndex]._traceMouseCursor;
					cardData._methods[eventCount]._order = curOrder;
					cardData._methods[eventCount]._params = actionParams;
					cardData._methods[cardData._methods.Count - 1]._methods = new UnityEvent();
				}

				cardData._methods[cardData._methods.Count - 1]._methods.AddListener(() => { action.Invoke(curOrder, ParamsToInts(actionParams)); }); // 메소드 할당
			}

			_cardDatas.items.Add(cardData);
		}

		Resources.UnloadAsset(txtData);
	}
}
