using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NomalEvent : InteractEvent
{
	public override void Initialize(PlayerInteraction interactor)
	{
		
	}
	public override void SuccessEvent(PlayerInteraction interactor)
	{
	}
	public override void FailEvent(PlayerInteraction interactor)
	{
	}
	public override void PreEvent(PlayerInteraction interactor)
	{
	}
	public override int GetAPCost(PlayerInteraction interactor)
	{
		return 0;
	}

	public override Stack<TagUEvent> GetEventStack(PlayerInteraction interactor)
	{
		return null;
	}

	public override bool GetStartCondition(PlayerInteraction interactor)
	{
		throw new System.NotImplementedException();
	}
}
