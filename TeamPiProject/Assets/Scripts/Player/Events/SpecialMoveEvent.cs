using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialMoveEvent : InteractEvent
{
	[SerializeField] private SpecialMoveDirecting _direction;
	public override void Initialize(PlayerInteraction interactor)
	{
		SpecialMoveData smData = interactor._selectedTargets[0].GetComponent<SpecialMoveData>();
		interactor._curCaster = smData._casterID;
		SpecialMoveDirecting dir = GameManager._Instance.gameObject.GetComponent<SpecialMoveDirecting>();
		SpecialMoveMethods.SpecialMoveMethod method = PlayerManager._Instance.smMethods.GetMethod(interactor._curCaster);
		dir._effect = method._effect;
		dir._effectPos = method._effectPos;
		dir._effectType = method._effecType;
	}
	public override void SuccessEvent(PlayerInteraction interactor)
	{
		interactor.ResetInteraction();

		// 필살기 데이터 갱신
		DataController._Instance._CurrentSpecialPoint = 0;
		GameManager._Instance.specialMoveUI.UpdateUI();

		// 이펙트 연출
		
	}
	public override void FailEvent(PlayerInteraction interactor)
	{
		interactor.ResetInteraction();
		Debug.Log("Special Point is low");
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

	public override bool GetStartCondition(PlayerInteraction interactor)
	{
		return DataController._Instance._CurrentSpecialPoint >= DataController._Instance._MaxSpecialPoint;
	}

	public override bool GetPopCondition(PlayerInteraction interactor)
	{
		return !_direction._isInvoke;
	}

	public override void PopFailedEvent(PlayerInteraction interactor)
	{
		Debug.Log("Proc Directing...");
	}

	public override void PopSuccessEvnet(PlayerInteraction interactor)
	{
	}
}
