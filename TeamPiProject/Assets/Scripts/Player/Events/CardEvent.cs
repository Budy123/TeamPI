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
	}

	public override void PreEvent(PlayerInteraction interactor)
	{
		switch (interactor._curCardData._cardItem._useType)
		{
			case 0: // 즉발사용

				break;
			case 1: // 적선택
			case 2: // 아군 선택
			case 3: // 타일 선택
			case 4: // 맵 전체
				PlayerCharacter pc = PlayerManager._Instance._curPlayer;
				PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
				PathFinder._Instance.DrawRange(nodes, Color.green, interactor._curCardData._cardItem._distance, interactor._selectedTargets[0].CompareTag("Tile"));
				pc.GetComponent<SkeletonRendererCustomMaterials>().enabled = true;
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
}
