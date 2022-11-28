using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Spine.Unity;
using static UnityEngine.GraphicsBuffer;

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

    // 002, 010
	public void TargetMove(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc.ExchangePosition(objs[order], !objs[order].CompareTag("Tile"));

		Debug.Log("card methods - target move");
	}

	// 007
	public void InstantHpChange(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();
		pc.DamagedCharacter(-list[0]);

		Debug.Log("card methods - Instant Hp Change");
	}

    // 008
	public void GetShield(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        pc.AddSheild(list[0]);

		Debug.Log("card methods - get shield");
	}

	// 009
	public void GiveShield(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		PlayerCharacter pc = objs[order].GetComponent<PlayerCharacter>();

        if (pc == null)
            Debug.LogError("Player Character Script Is Null");

		pc.AddSheild(list[0]);

		Debug.Log("card methods - Give shield");
	}

	// 012
	public void PickCard(int order, List<int> list)
	{
		CardManager._Instance.CardToHand(list[0]);

		Debug.Log("card methods - pick card");
	}

	// 014
	public void KnockBack(int order, List<int> list) // 예를 들어 넉백은 카드 뽑기 = 0, 적 선택 + 데미지 + 넉백 = 1이므로, order = 1
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		objs[order].GetComponent<Character>().KnockBack(pc.transform, 1);

		Debug.Log("card methods - Give shield");
	}

    // 015
	public void HpChangedHeal(int order, List<int> list)
    {
        List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
        int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
        PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
        Character target = objs[order].GetComponent<Character>();
        pc.AttackCharacter(target, -list[0]);

        Debug.Log("card methods - hp changed");
    }

	// 019
	public void HpRandomChanged(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

        int damage = Random.Range(list[0], list[2]);
        pc.AttackCharacter(target, damage);

		Debug.Log("card methods - hp random changed");
	}

	// 021
	public void HpChangedInRange(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);

        for(int y = 0; y < nodes.GetLength(0); y++)
        {
            for(int x = 0; x < nodes.GetLength(1); x++)
            {
                if(nodes[y, x]._tile._ObjectOnTile != null)
                {
					Character target = nodes[y, x]._tile._ObjectOnTile.GetComponent<Character>();
                    if (target != null)
                    {
                        pc.AttackCharacter(target, list[0]);
                    }
				}
			}
		}

		Debug.Log("card methods - Hp Changed In Range");
	}

	// 022
	public void AddAP(int order, List<int> list)
	{
        DataController._Instance.SetAP(DataController._Instance._CurrentAP + list[0]);

		Debug.Log("card methods - Add AP");
	}

    // 101
    public void Brandish(int order, List<int> list)
    {
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

        Character berserker = PlayerManager._Instance.GetPlayer(1); // 1은 버서커의 ID
        int damage = list[0];
        if (berserker._CurrentHp <= (berserker._MaxHp * 0.5))
            damage = list[2];
		pc.AttackCharacter(target, damage);

		Debug.Log("card methods - Brandish");
	}

	// 102
	public void TearEnemy(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		Character berserker = PlayerManager._Instance.GetPlayer(1); // 1은 버서커의 ID
		
		berserker._CurrentHp += pc.AttackCharacter(target, list[0]);

		Debug.Log("card methods - Tear Enemy");
	}

	// 103
	public void GnawEnemy(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		pc.AttackCharacter(target, list[0]);
		if (target._CurrentHp <= 0)
		{
			pc.DamagedCharacter(-list[2]);
		}

		Debug.Log("card methods - Gnaw Enemy");
	}

	// 104 // 여기부터 기존 함수 쓰기 시작함. 위에는 바꿔줘야 됨
	public void Violentization(int order, List<int> list)
	{
		AddAP(order, list);

		Character berserker = PlayerManager._Instance.GetPlayer(1); // 1은 버서커의 ID
		if (berserker._CurrentHp <= (berserker._MaxHp * 0.5))
			CardManager._Instance.CardToHand(list[2]);

		Debug.Log("card methods - Violentization");
	}

	// 105
	public void Brave(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);

		int enemyCount = 0;
		for (int y = 0; y < nodes.GetLength(0); y++)
		{
			for (int x = 0; x < nodes.GetLength(1); x++)
			{
				if (nodes[y, x]._tile._ObjectOnTile != null)
				{
					if (nodes[y, x]._tile._ObjectOnTile.tag == "Enemy")
					{
						enemyCount++;
					}
				}
			}
		}

		pc.AddSheild(enemyCount * list[0]);

		Debug.Log("card methods - Brave");
	}

	// 108
	public void FirstAid(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		Character target = objs[order].GetComponent<Character>();

		int healValue = -list[0];

		if (target._CurrentHp <= (target._MaxHp * 0.5f))
		{
			healValue = -list[2];
		}

		pc.AttackCharacter(target, healValue);

		Debug.Log("card methods - First Aid");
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
