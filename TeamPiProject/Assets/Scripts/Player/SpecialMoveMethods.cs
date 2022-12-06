using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SpecialMoveMethods : MonoBehaviour
{
	[System.Serializable]
    public class SpecialMoveMethod
    {
		public enum EffectSpawnPos { Caster, World, ClickPos}
		public int _casterId;
		public List<TagUEvent> _methods;
		public GameObject _effect;
		public Vector2 _effectPos;
		public EffectSpawnPos _effecType;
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
		PlayerCharacter pc = PlayerManager._Instance.GetPlayer(2); // 궁수의 id

		PathFinder.Node[,] nodes = PathFinder._Instance.CalculateMovableRange(pc.transform.position, PathFinder._Instance._maxRoadLenght);
		List<PathFinder.Node> nodesInRange = PathFinder._Instance.GetMovableRangeBasePathFinding(nodes, 6, false);

		List<Enemy> enemies = new List<Enemy>();
		for (int i = 0; i < nodesInRange.Count; i++)
		{
			if (nodesInRange[i]._tile._ObjectOnTile != null)
			{
				Enemy target = nodesInRange[i]._tile._ObjectOnTile.GetComponent<Enemy>();
				if (target != null)
				{
					enemies.Add(target);
				}
			}
		}

		for(int i = 0; i < 10; i++)
		{
			if(enemies.Count > 0)
            {
				int rand = Random.Range(0, enemies.Count);
				pc.AttackCharacter(enemies[rand], 5);
			}
		}

		Debug.Log("Arrow Rain");
	}

	// 광전사 - 불멸자
	public void Immortal()
	{
		Character berserker = PlayerManager._Instance.GetPlayer(1); // 1은 버서커의 ID
		BuffManager._Instance.ActiveBuff(6, 3, berserker); // 불사

		Debug.Log("Immortal");
	}

	// 방패기사 - 용기의 함성
	public void ShoutOfCourage()
	{
		for (int i = 0; i < PlayerManager._Instance._PlayersList.Count; i++)
		{
			if (PlayerManager._Instance._PlayersList[i]._isLive)
			{
				BuffManager._Instance.ActiveBuff(5, 1, PlayerManager._Instance._PlayersList[i]); // 무적
			}
		}

		Debug.Log("Shout Of Courage");
	}

	// 주술사 - 부활
	public void ReviveAll()
	{
		Character berserker = PlayerManager._Instance.GetPlayer(1); // 1은 버서커의 ID

		for (int i = 0; i < PlayerManager._Instance._PlayersList.Count; i++)
		{
			if (!PlayerManager._Instance._PlayersList[i]._isLive)
			{
				PlayerManager._Instance._PlayersList[i].ReviveProc(50);
			}
		}

		Debug.Log("Revive All");
	}
	// 현자 - 각성
	public void Awakeness()
	{
		for (int i = 0; i < PlayerManager._Instance._PlayersList.Count; i++)
		{
			if (PlayerManager._Instance._PlayersList[i]._isLive)
			{
				BuffManager._Instance.ActiveBuff(3, 1, PlayerManager._Instance._PlayersList[i]); // 강화
			}
		}

		Debug.Log("Awakeness");
	}

}
