using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractEvent : MonoBehaviour
{
	public string _eventTag;
	public abstract void Initialize(PlayerInteraction interactor); // 초기 세팅을 하는 함수
	public abstract void SuccessEvent(PlayerInteraction interactor); // 성공(모든 이벤트 실행) 시에 실행되는 이벤트
	public abstract void PreEvent(PlayerInteraction interactor); // 사전에 실행되는 이벤트
	public abstract void FailEvent(PlayerInteraction interactor); // 실패(이벤트 실행 도중 중단) 시에 실행되는 이벤트
	public abstract Stack<TagUEvent> GetEventStack(PlayerInteraction interactor); // 이벤트 스택을 반환
	public abstract int GetAPCost(PlayerInteraction interactor); // 소모되는 APCost를 반환
}
