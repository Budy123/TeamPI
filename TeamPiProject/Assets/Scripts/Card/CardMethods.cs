using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Spine.Unity;

public class CardMethods : MonoBehaviour
{
    [Header("Player Order Num")]
    [SerializeField] private int _playerOrder = 1;


    // 모든 함수는 (order, List<int>)의 형태로 매개변수를 받아야 함.
    public void Test(int order, List<int> list) { } 

    // 001
    public void HpChanged(int order, List<int> list)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        Character target = objs[order].GetComponent<Character>();
        pc.AttackCharacter(target, list[0]);
        Debug.Log("card methods - hp changed");
    }

    // 002
	public void TargetMove(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc.ExchangePosition(objs[order], !objs[order].CompareTag("Tile"));

		Debug.Log("card methods - target move");
	}

	public void HpChangedHeal(int order)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        Character target = objs[order].GetComponent<Character>();
        pc.AttackCharacter(target, -pc._CurrentDamage);
        Debug.Log("card methods - hp changed");
    }

    public void GetShield()
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        pc.AddSheild(10);
        Debug.Log("card methods - get shield");
    }

    public void KnockBack(int order) // 예를 들어 넉백은 카드 뽑기 = 0, 적 선택 + 데미지 + 넉백 = 1이므로, order = 1
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        objs[order].GetComponent<Character>().KnockBack(pc.transform, 1);
    }

    

    public void PickCard(int num)
    {
        CardManager._Instance.CardToHand(num);

        Debug.Log("card methods - pick card");
    }


    #region status ailment

    public void Get_Stun(int round)
    {
        //기절
        int curRound = TurnManager._Instance._Round;
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        Character target = objs[_playerOrder].GetComponent<Character>();
        target.CreateBuff(target, 0, curRound + round, 2); //target, type, round, icon[]
    }

    public void Get_Leashed(int round)
    {
        //속박
        int curRound = TurnManager._Instance._Round;
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        Character target = objs[_playerOrder].GetComponent<Character>();
        target.CreateBuff(target, 0, curRound + round, 2);
    }

    public void Get_DmgBuff(int round)
    {
        //피해량 증가
        int curRound = TurnManager._Instance._Round;
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        PlayerCharacter target = objs[_playerOrder].GetComponent<PlayerCharacter>();
        target.GetDmgBuff(target, target._CurrentDamage);
        target.CreateBuff(target, 0, curRound + round, 2);
    }

    public void Get_DmgWeaked(int order)
    {
        //피해량 감소
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        PlayerCharacter target = objs[order].GetComponent<PlayerCharacter>();
        target.GetDmgBuff(target, -target._CurrentDamage);
    }

    public void Get_Weaked()
    {
        //받는 피해량 증가 (약점)
    }

    public void Get_Poisoned()
    {
        //독 (도트뎀)
    }

    #endregion
}
