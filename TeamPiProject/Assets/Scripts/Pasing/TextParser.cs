/*using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static BackgroundManager;

public class TextParser : MonoBehaviour
{
	public string GetAssetPathWithAssetName(string name)
	{
		name.Replace('_', '\\');
		string[] names = name.Split('_');
		string returnValue = "";
		for(int i = 0; i < names.Length - 1; i++)
		{
			returnValue += names[i];
		}

		return returnValue;
	}

	// 대화 장소 상수
	const int CardCode = 0;
	const int CardName = 1;
	const int CardImage = 2;
	const int CardEmblem = 3;
	const int CardCost = 4;
	const int CardGrade = 5;
	const int AbilityTypeStart = 6;
	const int AbilityColumnCount = 8;
	public Dictionary<int, BackgroundData> ParseBGData(string _txtName)
	{
		Dictionary<int, BackgroundData> backgroundData = new Dictionary<int, BackgroundData>();
		TextAsset txtData = Resources.Load<TextAsset>(_txtName);

		string[] data = txtData.text.Split('\n');

		for (int i = 1; i < data.Length; i++)
		{
			string[] row = data[i].Split('\t');
			if (row[CardCode].Equals("")) break;

			CardItem cardData = new CardItem();

			cardData._name = row[CardName];
			cardData._sprite = AssetDatabase.LoadAssetAtPath(GetAssetPathWithAssetName(row[CardImage]), typeof(Sprite)) as Sprite;
			cardData._emblemSprite = AssetDatabase.LoadAssetAtPath(GetAssetPathWithAssetName(row[CardEmblem]), typeof(Sprite)) as Sprite;
			cardData._cost = int.Parse(row[CardCost]);
			cardData._grade = int.Parse(row[CardGrade]);
			bgD.bgID = int.Parse(row[BGIDPos]);
			bgD.bgSpotName = row[BGNamePos].Replace("\r", "");
			bgD.bgFileName = row[BGFilePos].Replace("\r", "");
			backgroundData.Add(bgD.bgID, bgD);
		}

		Resources.UnloadAsset(txtData);

		return backgroundData;
	}
}
*/