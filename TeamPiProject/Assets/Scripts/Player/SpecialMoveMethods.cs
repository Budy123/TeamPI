using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpecialMoveMethods : MonoBehaviour
{
	[System.Serializable]
    public class SpecialMoveMethod
    {
		public int _casterId;
		public List<TagUEvent> _methods;
	}

	public List<SpecialMoveMethod> _methods;

	public SpecialMoveMethod GetMethod(int casterID)
	{
		for(int i = 0; i < _methods.Count; i++)
		{
			if (_methods[i]._casterId == casterID)
			{
				return _methods[i];
			}
		}

		return null;
	}

	// 궁수 - 화살비
	public void ArrowRain()
	{
		Debug.Log("Arrow Rain");
		/*List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");*/
	}

	// 광전사 - 불멸자
	public void Immortal()
	{
		/*List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");*/
	}

	// 방패기사 - 용기의 함성
	public void ShoutOfCourage()
	{
		/*List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");*/
	}

	// ??? - 부활
	public void ReviveAll()
	{
		/*List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");*/
	}
	// ??? - 각성
	public void Awakeness()
	{
		/*List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");*/
	}

}
