using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class CardEvent : InteractEvent
{
	public override void Initialize(PlayerInteraction interactor)
	{
		interactor._curCardData = interactor._selectedTargets[0].GetComponent<CardInfo>();
		interactor._curCaster = interactor._curCardData._cardItem._caster;

		CardManager._Instance._useEmitter.EventReference = CardManager._Instance._soundEvents.GetSoundEventData("CardUse")._soundEvent;
		CardManager._Instance._useEmitter.Play();
	}

	public override void SuccessEvent(PlayerInteraction interactor)
	{
		interactor.ResetInteraction();
		CardManager._Instance.DoCard(); // 카드 삭제

		// 필살기 데이터 갱신
		DataController._Instance._CurrentSpecialPoint++;
		GameManager._Instance.specialMoveUI.UpdateUI();
	}

	public override void FailEvent(PlayerInteraction interactor)
	{
		interactor.CardRearrangement(); // 카드 재정렬
		interactor.ResetInteraction();
		Debug.Log("AP is low");
	}

	public override void PreEvent(PlayerInteraction interactor)
	{
		interactor._isTileSelect = interactor._curCardData._cardItem._methods[0]._traceCursor;

		PlayerCharacter pc = PlayerManager._Instance._curPlayer;
		TagUEvent.Parameter param = interactor._curCardData._cardItem.GetParameter(interactor._curCardData._cardItem._methods[0], TagUEvent.Parameter.ParamType.Distance);

		switch (interactor._curCardData._cardItem._methods[0]._tag)
		{
			case "": // 즉발사용

				break;
			case "Enemy": // 적선택
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					tags.Add("Player");
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}

				break;
			case "Player": // 아군 선택
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					tags.Add("Enemy");
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}

				break;
			case "Character":
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}
				break;
			case "Tile": // 타일 선택
				if(!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, true, tags);
				}
				
				//pc.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
				break;
		}

		

		CardManager._Instance.GetCardEnlarge(interactor._curCardData);
		interactor._cardIsUp = true;
		interactor._isProcEvent = true;
	}

	public override int GetAPCost(PlayerInteraction interactor)
	{
		return interactor._curCardData._cardItem._cost;
	}

	public override Stack<TagUEvent> GetEventStack(PlayerInteraction interactor)
	{
		return new Stack<TagUEvent>(interactor._curCardData._methods);
	}

	public override bool GetStartCondition(PlayerInteraction interactor)
	{
		PlayerCharacter pc = PlayerManager._Instance._curPlayer;

		// 기절 상태가 아니거나, AP가 충분하다면
		return !pc._isGetStunned && DataController._Instance._CurrentAP >= GetAPCost(interactor);
	}

	public override bool GetPopCondition(PlayerInteraction interactor)
	{
		return true;
	}

	public override void PopFailedEvent(PlayerInteraction interactor)
	{
		
	}

	public override void PopSuccessEvnet(PlayerInteraction interactor)
	{
		interactor._isTileSelect = interactor._curCardData._cardItem._methods[0]._traceCursor;

		PlayerCharacter pc = PlayerManager._Instance._curPlayer;
		TagUEvent.Parameter param = interactor._curCardData._cardItem.GetParameter(interactor._curCardData._cardItem._methods[0], TagUEvent.Parameter.ParamType.Distance);

		switch (interactor._curCardData._cardItem._methods[0]._tag)
		{
			case "": // 즉발사용

				break;
			case "Enemy": // 적선택
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					tags.Add("Player");
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}

				break;
			case "Player": // 아군 선택
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					tags.Add("Enemy");
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}

				break;
			case "Character":
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, false, tags);
				}
				break;
			case "Tile": // 타일 선택
				if (!interactor._isTileSelect && param != null)
				{
					List<string> tags = new List<string>();
					PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
					PathFinder._Instance.DrawRange(nodes, DataController._Instance._playerRangeTile, param._data, true, tags);
				}

				//pc.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
				break;
		}
	}
}
