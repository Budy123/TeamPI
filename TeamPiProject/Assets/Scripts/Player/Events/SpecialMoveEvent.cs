using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialMoveEvent : InteractEvent
{
	public override void Initialize(PlayerInteraction interactor)
	{
		SpecialMoveData smData = interactor._selectedTargets[0].GetComponent<SpecialMoveData>();
		interactor._curCaster = smData._casterID;
	}
	public override void SuccessEvent(PlayerInteraction interactor)
	{
		interactor.ResetInteraction();

		// 필살기 데이터 갱신
		DataController._Instance._CurrentSpecialPoint = 0;
		GameManager._Instance.specialMoveUI.UpdateUI();

		// 컷씬 연출
		PlayerManager._Instance._curPlayer._smIndicator.SetUI();
	}
	public override void FailEvent(PlayerInteraction interactor)
	{
		interactor.ResetInteraction();
	}
	public override void PreEvent(PlayerInteraction interactor)
	{
		interactor._isProcEvent = true;
	}
	public override int GetAPCost(PlayerInteraction interactor)
	{
		return 0;
	}

	public override Stack<TagUEvent> GetEventStack(PlayerInteraction interactor)
	{
		PlayerCharacter pc = PlayerManager._Instance._curPlayer;
		Stack<TagUEvent> stack = pc._statusUI.GetComponent<SpecialMoveData>()._methods;
		return new Stack<TagUEvent>(stack);
	}
}
