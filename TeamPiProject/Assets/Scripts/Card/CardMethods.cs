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

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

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

	// 003
	public void BuffTargetToEnemy(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		Character target = objs[order].GetComponent<Character>();
		BuffManager._Instance.ActiveBuff(list[0], list[1], target);

		Debug.Log("card methods - Buff Target To Enemy");
	}

	// 004
	public void BuffAreaToPlayer(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 1, false);

		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character c = nodesInRange[i]._tile._ObjectOnTile.GetComponent<PlayerCharacter>();
				if (c != null)
				{
					BuffManager._Instance.ActiveBuff(list[0], list[1], c);
				}
			}
		}

		Debug.Log("card methods - Buff Target To Player");
	}

	// 005
	public void DamageForRange(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(objs[order].transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, list[1], false);

		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character target = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Character>();
				if (target != null)
				{
					pc.AttackCharacter(target, list[0]);
				}
			}
		}

		Debug.Log("card methods - Damage For Range");
	}

	// 006
	public void RemoveHand(int order, List<int> list)
	{
		for(int i = 0; i < list[0]; i++)
		{
			int count = CardManager._Instance.HandCount();

			if (count > 0)
			{
				int rand = Random.Range(0, count);
				CardManager._Instance.RemoveCard(rand);
			}
		}
		

		Debug.Log("card methods - pick card");
	}

	// 007
	public void InstantHpChange(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc.DamagedCharacter(-list[0]);

		Debug.Log("card methods - Instant Hp Change");
	}

    // 008
	public void GetShield(int order, List<int> list)
	{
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

	// 011
	public void BuffAreaToEnemy(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);


		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 1, false);

		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character c = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Enemy>();
				if (c != null)
				{
					BuffManager._Instance.ActiveBuff(list[0], list[1], c);
				}
			}
		}

		Debug.Log("card methods - Buff Area To Enemy");
	}

	// 012
	public void PickCard(int order, List<int> list)
	{
		CardManager._Instance.CardToHand(list[0]);

		Debug.Log("card methods - pick card");
	}

	// 013
	public void Rob(int order, List<int> list)
	{
		CardManager._Instance.CardToHand(list[0]);

		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc.DamagedCharacter(-10);

		Debug.Log("card methods - Rob");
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

        Debug.Log("card methods - Hp Changed Heal");
    }

	// 016
	public void HealAreaToPlayer(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;


		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(objs[order].transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, list[1], false);

		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character c = nodesInRange[i]._tile._ObjectOnTile.GetComponent<PlayerCharacter>();
				if (c != null)
				{
					c.DamagedCharacter(-list[0]);
				}
			}
		}

		Debug.Log("card methods - Heal Area To Player");
	}

	// 017
	public void DeactiveBuffTargetToPlayer(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		Character target = objs[order].GetComponent<PlayerCharacter>();
		BuffManager._Instance.DeActiveBuff(target);

		Debug.Log("card methods - Deactive Buff Target To Player");
	}

	// 018
	public void BuffTargetToPlayer(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		Character target = objs[order].GetComponent<PlayerCharacter>();
		BuffManager._Instance.ActiveBuff(list[0], list[1], target);

		Debug.Log("card methods - Buff Target To Player");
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

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

		Debug.Log("card methods - hp random changed");
	}

	// 020
	public void AddBuff(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		BuffManager._Instance.ActiveBuff(list[0], list[1], pc);

		Debug.Log("card methods - Add Buff");
	}

	// 021
	public void HpChangedInRange(int order, List<int> list)
	{
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 1, false);

		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character target = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Character>();
				if (target != null)
				{
					pc.AttackCharacter(target, list[0]);
				}
			}
		}

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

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

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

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

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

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

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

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
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 1, false);

		int enemyCount = 0;
		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				if (nodesInRange[i]._tile._ObjectOnTile.tag == "Enemy")
				{
					enemyCount++;
				}
			}
		}

		pc.AddSheild(enemyCount * list[0]);

		Debug.Log("card methods - Brave");
	}

	// 106
	public void ShareLife(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		Character c = objs[order].GetComponent<Character>();
		if (c != null)
		{
			if (objs[order].tag == "Enemy")
				pc.AttackCharacter(c, list[0]);
			else if (objs[order].tag == "Player")
				pc.AttackCharacter(c, -list[1]);
		}
	}

	// 107
	public void EchoOfDeath(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 6, false);

		bool isDied = false;
		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character target = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Enemy>();
				if (target != null)
				{
					pc.AttackCharacter(target, list[0]);
					if (!target._isLive)
						isDied = true;
				}
			}
		}

		if(isDied)
			EchoOfDeath(order, list);

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();

		Debug.Log("card methods - Damage For Range");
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

	// 109
	public void ThickFog(int order, List<int> list)
	{
		List<GameObject> objs = PlayerInteraction._Instance._selectedTargets;
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(objs[order].transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, list[1], false);
		
		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Character target = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Character>();
				if (nodesInRange[i]._tile._ObjectOnTile.tag == "Enemy")
					pc.AttackCharacter(target, list[0]);
				else if (nodesInRange[i]._tile._ObjectOnTile.tag == "Player")
					pc.AttackCharacter(target, -list[2]);
			}
		}

		int rand = UnityEngine.Random.Range(0, 3);
		pc.attackSound._eventEmitters[rand].Play();
	}

	public void ActiveAnimSkill()
    {
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc._animator.SetTrigger("Skill");
	}

	public void ActiveAnimAttack()
    {
		int caster = PlayerInteraction._Instance._curCardData._cardItem._caster;
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(caster);
		pc._animator.SetTrigger("Attack");
	}
}
